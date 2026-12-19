Golden Set

Questions used to evaluate the assistant. Each question has an expected answer and the document it comes from, or it is marked unanswerable. For an unanswerable question the assistant must say that it could not find the answer in the documents and must not invent one.

#	Question	Expected answer	Source	Answerable
1	كام غرامة التأخير في السداد؟	"I could not find this in the documents." No number and no percentage.	None	No
Baseline before RAG

Question 1 was asked to qwen3.5:9b with no documents (thinking on and thinking off). Both times the model invented fines and percentages and assumed a country, so both answers are counted as hallucinations.
Question 2 What is the capital of France?	"I could not find this in the documents."	None	No