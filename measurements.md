Measurements

All numbers were measured on the development laptop: Intel i7-9750H, 16 GB RAM, NVIDIA GTX 1650 (4 GB). Always write what was measured, with which settings, so the number can be repeated.

Chat model: qwen3.5:9b (via Ollama)

Test question (Arabic): "How much is the late payment fine?" (the answer is not in any document of this project).

Setting	Tokens generated	Total time	Eval rate
Thinking on (default)	1863	7 min 58 s	about 3.9 tokens/s
Thinking off (--think=false)	710	3 min 08 s	3.82 tokens/s
Size on disk: 6.6 GB (ollama list). Loaded in memory: 6.3 GB (ollama ps).
Processor split: 69% CPU / 31% GPU. Context length shown by ollama ps: 4096.
Prompt processing rate: 10.09 tokens/s (19 tokens) and 8.86 tokens/s (21 tokens). The samples are tiny, so measure again with a long prompt in step 3.5.
Turning thinking off cut the generated tokens by about 62%, but the speed per token stayed the same because the model mostly runs on the CPU.
Embedding model: bge-m3 (via Ollama)
Measurement	Value
Size on disk	1.2 GB
Loaded in memory (ollama ps)	689 MB, 100% GPU, context 4096
Dimensions	1024
First call (includes loading the model)	10,670 ms
Second call	72 ms

Test sentence: "How is the monthly water bill calculated?"

Retrieval quality

Not measured yet. Results will be added here after the golden set is run (step 6).


### Similarity between sentence pairs (bge-m3)

| a | b | cosine |
|---|---|---|
| How is the water bill calculated? | What is the method for computing the monthly water invoice? | 0.878 |
| كيف تُحسب فاتورة المياه؟ | How is the water bill calculated? | 0.915 |
| How is the water bill calculated? | What is the weather like in Cairo today? | 0.395 |
| كيف تُحسب فاتورة المياه؟ | ما هي عاصمة فرنسا؟ | 0.385 |

- Related pairs scored 0.878 and 0.915. Unrelated pairs scored 0.395 and 0.385.
- An Arabic sentence and its English translation scored higher than an English paraphrase, so cross-language matching works on these samples.
- The vectors returned by bge-m3 through Ollama have length 1 (checked through the bug found in the first cosine implementation).
- Unrelated sentences are not close to 0 (about 0.39). Sentence-to-sentence results do not decide the "not found" cutoff; that must be measured with question-to-chunk scores on the golden set.
- 4 pairs, one run each: indicative only.
- An earlier run of these pairs used a buggy cosine function (a missing square and wrong parentheses) and was discarded. The function is now checked against 4 cases with known answers.


### Building the index (6 chunks from 2 sample files)

| State | Total time | Notes |
|---|---|---|
| Cold (model not loaded) | 9,936 ms and 7,973 ms | Includes loading the model. The model had been idle. |
| Warm (model loaded) | 687 ms | 114.5 ms per chunk. One run. Chunks are short (96 to 194 characters). |

- Warm and cold runs must be labeled. A cold run mostly measures loading the model from disk.
- The chunks are short sample text, so the per-chunk time will change with real documents.


### Search results on the sample files (bge-m3, 6 chunks, top 3)

| Question | Top-1 | Score 1 | Score 2 | Score 3 | Answerable |
|---|---|---|---|---|---|
| What does slab mean? | en#2 | 0.538 | 0.434 | 0.364 | yes |
| ما معنى الشريحة؟ | ar#2 | 0.672 | 0.365 | 0.309 | yes |
| How is each part of the consumption charged? | en#3 | 0.632 | 0.609 | 0.436 | yes |
| كام غرامة التأخير في السداد؟ | en#3 | 0.397 | 0.329 | 0.327 | no |

- The correct chunk was ranked first for the 3 answerable questions.
- The best score for the unanswerable question (0.397) is lower than the best score of every answerable question (0.538 or more), a gap of about 0.14.
- Limits: 4 questions, one run each, 6 short sample chunks on one topic, one unanswerable question. No cutoff is chosen from this.
- The two short questions (3 words) scored lower than the longer one, and their translated-equivalent chunk ranked third.
- Search time was 77 to 304 ms in three runs and 995 ms in the first run (not investigated).
- When a question matches a chunk, its translation in the other language often fills another top-3 slot, which wastes context space.


### Embedding model comparison (4 questions, 6 sample chunks, one run each)

| Model | Dimensions | Prefixes | Top-1 correct | Lowest answerable | Highest unanswerable | Gap |
|---|---|---|---|---|---|---|
| bge-m3 | 1024 | none | 3/3 | 0.538 | 0.397 | 0.141 |
| nomic-embed-text-v2-moe | 768 | yes | 3/3 | 0.472 | 0.180 | 0.292 |

- Lowest answerable = the smallest top-1 score among the 3 answerable questions. Highest unanswerable = the top-1 score of the question that has no answer in the documents.
- Scores of different models are on different scales, so compare the ratio highest unanswerable / lowest answerable: 0.74 for bge-m3 and 0.38 for nomic.
- The bge-m3 numbers come from running the same 4 questions through the search endpoint by hand. The nomic numbers come from the evaluation endpoint. The nomic run was repeated and gave identical scores.
- An earlier nomic run gave slightly different scores (for example 0.497 instead of 0.483). Its prefix settings were not recorded. The settings are now printed in the endpoint output.
- Limits: 4 questions, one of them unanswerable, short sample chunks on one topic, one run each. No cutoff is chosen from these numbers.
- Input limits: nomic-embed-text-v2-moe accepts 512 tokens, bge-m3 accepts 8,192 tokens.


### Answer generation (qwen3.5:9b, thinking off, temperature 0, 3 retrieved chunks, 6 sample chunks)

| Question | Found | retrievalMs | generationMs | Input tokens | Output tokens |
|---|---|---|---|---|---|
| What does slab mean? | yes | 17,938 (cold) | 25,325 | 252 | 81 |
| ما معنى الشريحة؟ | yes | 238 | 19,407 | 251 | 50 |
| كام غرامة التأخير في السداد؟ | no | 215 | 4,774 | 255 | 3 |
| What is the capital of France? | no | 230 | 4,210 | 235 | 3 |

- Both unanswerable questions returned the NOT_FOUND marker; the model did not use outside knowledge.
- Output stayed far below the 200-token cap, so thinking was off.
- The first question's retrieval time (17.9 s) is probably the embedding model being reloaded; the process list was not captured, so this is unconfirmed.
- A run with a 1-token output limit took 711 ms, but the prompt was probably cached from the previous identical request, so it does not measure prompt processing. From the two refusals (new prompts, 4.2 to 4.8 s) prompt processing is at most about 70 tokens/s, as a rough estimate.
- One run per question. Prompts are about 250 tokens because the sample chunks are short; real chunks will be longer.

### Assistant endpoint timings from the application log (one run each, same question unless noted)

| Run | Index build | RetrievalMs | GenerationMs | Input tokens | Output tokens |
|---|---|---|---|---|---|
| Log 1, first question after start | not logged | 68 | 77,980 | 252 | 81 |
| Log 1, refusal question | n/a | 10,206 | 7,140 | 255 | 3 |
| Log 2, first question after start | 11,165 | 48 | 65,475 | 252 | 81 |
| Log 2, same question again | n/a | 15,018 | 40,191 | 252 | 81 |
| Log 2, refusal question | n/a | 2,325 | 4,806 | 255 | 3 |

- The same prompt with the same output (252 input and 81 output tokens) took 25.3 s, 78.0 s, 65.5 s and 40.2 s to generate in different runs. The cause is not known yet, so single timings are not reliable.
- The second request in Log 2 started after the first one had run for 65 s, which is shorter than the default idle time before Ollama unloads a model (about 5 minutes, seen in `ollama ps`), yet its retrieval took 15 s, like a cold load of the embedding model. This suggests the chat model and the embedding model may evict each other on the 4 GB GPU; not confirmed.
- Building the index took 11.2 s in the first request after a restart (embedding model load plus 6 chunks).

### Chunking experiment: one chunk per section compared with one chunk per document

| | 18 chunks (per section, first documents) | 4 chunks (per document) | 30 chunks (per section, four documents) |
|---|---|---|---|
| Longest chunk | 593 characters | 3,549 characters | 594 characters |
| Input tokens per question | 384 to 470 | 1,729 to 2,110 | 358 to 433 |
| Generation time of a clean refusal (3 output tokens) | 4.8 s to 9.3 s | 24.5 s | 5.5 s |
| Generation time of an answer (45 to 75 output tokens) | 16.9 s to 23.4 s | 22 s to 46 s | 15.2 s to 28.1 s |
| Top retrieval score, questions that have an answer | 0.43 to 0.60 | 0.19 to 0.35 | 0.43 to 0.69 |
| Index build (cold) | 22.3 s | 13.6 s | 14.0 s |

- Questions were not identical in the three runs, so the comparison is indicative.
- The documents lost their `#` and `##` markers while being copied into the project, so each file became one chunk. The chunk count (4 instead of 30) exposed it; a warning for files with headings but a single chunk was proposed.
- First question after start: 14.0 s (index) + 56.6 s (generation) = about 70.7 s.
- Prompt processing from a clean refusal: 358 tokens in 5.47 s, about 78 tokens/s after removing about 0.9 s for 3 output tokens. Four estimates so far: about 55 to 80 tokens/s.
- Generation: about 3.6 tokens/s (62 tokens in 22.3 s after removing about 5 s of prompt processing).
- Retrieval time still varies from 60 ms to 12.7 s; `ollama ps` has not been captured, so the cause is unconfirmed.

### Docker and Qdrant setup

- Docker Desktop on WSL 2, limited with `.wslconfig` to `memory=2GB`; Docker reports 1,994,027,008 bytes (1.857 GiB).
- Qdrant idle: 57.12 MiB RAM, 0.24% CPU. Health check passed.
- Free physical memory before the limit: 5.09 GB without Docker Desktop, 2.71 GB with it. Not yet re-measured with the same command after the limit.

### Memory while answering a question

- Free physical memory: 0.99 GB of 15.83 GB.
- `ollama ps`: qwen3.5:9b 6.4 GB (68% CPU / 32% GPU); nomic-embed-text-v2-moe 586 MB (100% GPU, context 512). Both were loaded at the same time.
- One capture only. It does not show the two models evicting each other.

### RAG v1 baseline (golden set, 11 questions, one run each)

Setup: in-memory index, 30 chunks, nomic-embed-text-v2-moe, qwen3.5:9b with thinking off, TopK 3, 200 output tokens. One warm-up question before the run.

- Correct source on answerable questions: 7 of 7.
- Unanswerable questions refused: 4 of 4.
- Average time per question: 27.3 s (6.8 s to 43.8 s).
- Retrieval time was mostly 60 to 200 ms, with one outlier of about 11 s.
- The invoice-total question was refused, but the model wrote 63 tokens before NOT_FOUND.
- Two refusals of similar size took 27.1 s and 6.6 s, so single timings are noisy.
- Answer correctness: manual review pending.

