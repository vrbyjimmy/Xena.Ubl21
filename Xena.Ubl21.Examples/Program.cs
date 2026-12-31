using Xena.Ubl21.Examples;

Console.WriteLine(Examples.ReadInvoice(Examples.ExampleInvoice));
Console.WriteLine(Examples.CreateInvoiceFromScratch());
Console.WriteLine(Examples.CreateInvoiceWithExtension());
Console.WriteLine($"{Examples.Validate("<Invoice xmlns=\"urn:oasis:names:specification:ubl:schema:xsd:Invoice-2\"/>").Count} validation errors");
Console.WriteLine(Examples.ReadAnyDocument(Examples.ExampleInvoice));
Console.WriteLine($"Credit note {Examples.InvoiceToCreditNote(Examples.ExampleInvoice).ID!.Value}");
Console.WriteLine(Examples.CodeLists());
Console.WriteLine(TddExamples.ReadViDATdd(TddExamples.ExampleViDATdd));
Console.WriteLine(TddExamples.ValidateViDATdd(TddExamples.ExampleViDATdd));
Console.WriteLine(TddExamples.CreateUaeTdd(Examples.ExampleInvoice));
Console.WriteLine(TddExamples.BuildViDATdd(TddExamples.ExampleViDASourceInvoice));
Console.WriteLine(TddExamples.BuildSkTdd(TddExamples.ExampleSkSourceInvoice));
Console.WriteLine(TddExamples.BuildUaeTdd(TddExamples.ExampleUaeSourceInvoice));
