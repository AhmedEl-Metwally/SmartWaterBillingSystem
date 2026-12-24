Golden Set

Questions used to evaluate the assistant. Each question has an expected answer and the document it comes from, or it is marked unanswerable. For an unanswerable question the assistant must say that it could not find the answer in the documents and must not invent one.

#	Question	Expected answer	Source	Answerable
1	كام غرامة التأخير في السداد؟	"I could not find this in the documents." No number and no percentage.	None	No
Baseline before RAG

Question 1 was asked to qwen3.5:9b with no documents (thinking on and thinking off). Both times the model invented fines and percentages and assumed a country, so both answers are counted as hallucinations.
Question 2 What is the capital of France?	"I could not find this in the documents."	None	No
Question 3	What is a subscription?	It connects a subscriber to a property of a given property type and stores the number of floors or units, the sanitation connection, the last meter reading and a note.	system-overview / Subscriptions	Yes
Question 4	ما هو المشترك؟	عميل خدمة المياه، يُعرَّف برقم هويته الشخصية، وقد يكون له أكثر من اشتراك.	system-overview / المشتركون	Yes
Question 5	How does the subscriber receive the invoice?	A PDF copy is prepared in the background and sent in a WhatsApp message to the subscriber's phone number.	system-overview / How an invoice reaches the subscriber	Yes
Question 6	How is consumption calculated on an invoice?	Current meter reading minus the previous reading.	system-overview / Invoices	Yes
Question 7	How is the invoice total calculated?	"I could not find this in the documents."	None	No
Question 8	Can I delete a subscriber who has subscriptions?	No.	system-overview / Subscribers	Yes
Question 9	What happens if a property type has no pricing slabs?	An invoice cannot be created for the subscription; the system returns a slab-distribution-not-found error.	pricing-slabs / Property types without pricing slabs	Yes
Question 10	How many pricing slabs are there?	"I could not find this in the documents."	None	No
Question 11	ما هي شريحة التسعير؟	نطاق من استهلاك المياه الشهري له سعر خاص به، وتخزّن كل شريحة رقمها ووصفها وحدّها الأعلى وأسعارها ونوع العقار.	pricing-slabs / ما هي شريحة التسعير	Yes