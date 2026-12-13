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