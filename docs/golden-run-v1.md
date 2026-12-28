# Golden set run: v1

Date: 2026-12-27 20:00. One run per question, after one warm-up question.

- Answerable questions with a correct source: 7 of 7
- Unanswerable questions refused: 4 of 4
- Average time per question: 27.3 s
- Answer correctness is judged by hand in the last column.

| # | Question | Found | Found as expected | Right source | Seconds | Sources | Answer | Answer correct? |
|---|---|---|---|---|---|---|---|---|
| 1 | كام غرامة التأخير في السداد؟ | False | True | n/a | 27.4 |  | I could not find this in the documents. / لم أجد هذا في المستندات. | |
| 2 | What is the capital of France? | False | True | n/a | 6.8 |  | I could not find this in the documents. / لم أجد هذا في المستندات. | |
| 3 | What is a subscription? | True | True | yes | 22.6 | system-overview.en.md / Subscriptions | A subscription connects a subscriber to a property of a given property type [1]. It stores details such as the number of floors or units, sanitation connection status, the last meter reading, and a note [1]. The system automatically assigns a unique subscription number when one is created [1]. | |
| 4 | ما هو المشترك؟ | True | True | yes | 37.9 | system-overview.ar.md / المشتركون | المشترك هو عميل خدمة المياه يُعرّف برقم الهوية الشخصية ويخزن في النظام معلوماته مثل الاسم والمحافظة ورقم الهاتف [1]. يمكن أن يكون للمشترك الواحد أكثر من اشتراك ولا يمكن حذفه إذا كان لديه اشتراكات نشطة [1]. | |
| 5 | How does the subscriber receive the invoice? | True | True | yes | 37.8 | system-overview.en.md / How an invoice reaches the subscriber | After an invoice is created, the system sends a PDF copy to the subscriber's phone number via a WhatsApp message [1]. If the subscriber has no phone number stored in the system, no message is sent [1]. Billing staff can also separately download the PDF copy of any invoice from the system by invoice number [1]. | |
| 6 | How is consumption calculated on an invoice? | True | True | yes | 25.6 | system-overview.en.md / Invoices | Consumption is calculated as the current meter reading minus the previous meter reading [1]. This calculation occurs when an invoice is created for a subscription and billing period [1]. The system records this value along with the start and end dates of the period [1]. | |
| 7 | How is the invoice total calculated? | False | True | n/a | 43.8 |  | I could not find this in the documents. / لم أجد هذا في المستندات. | |
| 8 | Can I delete a subscriber who has subscriptions? | True | True | yes | 32.7 | system-overview.en.md / Subscribers; system-overview.en.md / What billing staff can do in the system | No, you cannot delete a subscriber who has subscriptions [1]. Billing staff can only delete a subscriber if they have no subscriptions [2]. | |
| 9 | What happens if a property type has no pricing slabs? | True | True | yes | 15.9 | pricing-slabs-en.md / Property types without pricing slabs | If a property type has no pricing slabs, the system cannot create an invoice for that subscription [1]. Instead, it returns an error stating that the slab distribution was not found [1]. This situation can occur with certain property types in the sample data [1]. | |
| 10 | How many pricing slabs are there? | False | True | n/a | 27.1 |  | I could not find this in the documents. / لم أجد هذا في المستندات. | |
| 11 | ما هي شريحة التسعير؟ | True | True | yes | 23.1 | pricing-slabs-ar.md / ما هي شريحة التسعير; system-overview.ar.md / شرائح التسعير | شريحة التسعير هي نطاق من استهلاك المياه الشهري الذي له سعر خاص به [1]. يتم تخزين معلومات مثل رقم الشريحة، وصفها، الحد الأعلى للاستهلاك، وسعر المتر المكعب لكل شريحة في النظام [1]. تُحدَّد هذه الشرائح لكل نوع عقار على حدة ويمكن تعديلها من قبل موظفي الفوترة [2]. | |
