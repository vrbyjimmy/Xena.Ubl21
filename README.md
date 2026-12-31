[![License: Apache 2.0](https://img.shields.io/badge/license-Apache--2.0-blue)](https://www.apache.org/licenses/LICENSE-2.0) [![NuGet: Xena.Ubl21](https://img.shields.io/nuget/v/Xena.Ubl21?label=Xena.Ubl21)](https://www.nuget.org/packages/Xena.Ubl21) [![NuGet: Xena.Ubl21.CodeLists](https://img.shields.io/nuget/v/Xena.Ubl21.CodeLists?label=Xena.Ubl21.CodeLists)](https://www.nuget.org/packages/Xena.Ubl21.CodeLists) [![NuGet: Xena.Ubl21.Tdd.Vida](https://img.shields.io/nuget/v/Xena.Ubl21.Tdd.Vida?label=Xena.Ubl21.Tdd.Vida)](https://www.nuget.org/packages/Xena.Ubl21.Tdd.Vida) [![NuGet: Xena.Ubl21.Tdd.Sk](https://img.shields.io/nuget/v/Xena.Ubl21.Tdd.Sk?label=Xena.Ubl21.Tdd.Sk)](https://www.nuget.org/packages/Xena.Ubl21.Tdd.Sk) [![NuGet: Xena.Ubl21.Tdd.Om](https://img.shields.io/nuget/v/Xena.Ubl21.Tdd.Om?label=Xena.Ubl21.Tdd.Om)](https://www.nuget.org/packages/Xena.Ubl21.Tdd.Om) [![NuGet: Xena.Ubl21.Tdd.Uae](https://img.shields.io/nuget/v/Xena.Ubl21.Tdd.Uae?label=Xena.Ubl21.Tdd.Uae)](https://www.nuget.org/packages/Xena.Ubl21.Tdd.Uae)

# Xena.Ubl21

**Read, write and validate OASIS UBL 2.1 documents in .NET.**

Xena.Ubl21 gives every one of the 65 documents of [OASIS UBL 2.1](https://docs.oasis-open.org/ubl/os-UBL-2.1/) (Invoice, CreditNote, Order, DespatchAdvice, Catalogue, ApplicationResponse…) a typed C# class, generated from the official schemas, and reads and writes them with validation by those schemas. It is a .NET port of [ph-ubl](https://github.com/phax/ph-ubl) by Philip Helger.

The companion package **Xena.Ubl21.CodeLists** has the 55 code lists of UBL 2.1 (currencies, countries, units of measure, payment means, MIME types, UN/LOCODE…) as enums and data.

The packages **Xena.Ubl21.Tdd.Vida**, **.Sk**, **.Om** and **.Uae** add the Peppol Tax Data Documents built on UBL 2.1: the ViDA pilot, the Slovak Republic, Oman and the United Arab Emirates, each with its schema, its classes and its official validation rules. See [Peppol Tax Data Documents](#peppol-tax-data-documents).

---

## Key features

*   **All of UBL 2.1:** 65 documents, all 1,282 types of the schemas: the common aggregate and basic components, the extension components, the UBL signature extension (sig, sac, sbc), XML Signature and XAdES 1.3.2 / 1.4.1.
*   **Typed values:** amounts and quantities are `decimal` (their scale kept: `1.50` stays `1.50`), dates and times keep their time zone (`XmlOffsetDate`, `XmlOffsetTime`, `XmlOffsetDateTime`), binary objects are `byte[]`, every attribute (`currencyID`, `schemeID`, `unitCode`…) is a property.
*   **Validation by the schemas** when a document is read and when it is written (on by default), or on its own, with line and position of every error. The schemas are embedded; nothing is read from disk or the network.
*   **Value semantics:** every class compares by value (`Equals`, `GetHashCode`) and makes deep copies (`Clone`).
*   **Concise:** implicit conversions from values (`invoice.ID = "INV-1"`, `line.InvoicedQuantity = 2m`), lists ready to add to.
*   **Fast:** generated readers and writers on `XmlReader` / `XmlWriter`, no reflection, no `XmlSerializer`.
*   **Helpers:** an invoice made into a credit note and back (`Ubl21InvoiceHelper`, `Ubl21CreditNoteHelper`), any document read without knowing its type (`Ubl21Marshaller.ReadAny`).
*   **Peppol Tax Data Documents:** the ViDA pilot, Slovak, Oman and UAE TDDs, built from a UBL invoice or credit note, read, written and validated by their schemas and their official Schematron rules (bundled).
*   **Checked against** every example of the OASIS UBL 2.1 distribution and every UBL test file of ph-ubl: each one is read, written and compared with the original.

---

## Installation

Xena.Ubl21 needs .NET 11.

```bash
dotnet add package Xena.Ubl21 --version 1.1.0
dotnet add package Xena.Ubl21.CodeLists --version 1.1.0   # the code lists, if you need them
```

## Quick start

```csharp
using Xena.Ubl21;
using Xena.Ubl21.Documents;

// Read (validated by the schema of the invoice)
InvoiceType invoice = Ubl21Marshaller.Invoice().Read("invoice.xml");

Console.WriteLine(invoice.ID!.Value);                                    // TOSL108
Console.WriteLine(invoice.IssueDate!.Value);                             // 2009-12-15
Console.WriteLine(invoice.LegalMonetaryTotal!.PayableAmount!.Value);     // 729
Console.WriteLine(invoice.LegalMonetaryTotal.PayableAmount.CurrencyID);  // EUR

foreach (var line in invoice.InvoiceLine)
{
    Console.WriteLine($"{line.ID!.Value}: {line.InvoicedQuantity!.Value} {line.InvoicedQuantity.UnitCode} {line.Item!.Name?.Value}");
}

// Write (validated again before anything is written)
Ubl21Marshaller.Invoice().Write(invoice, "copy.xml");
string xml = Ubl21Marshaller.Invoice().WriteToString(invoice);
```

## Creating a document

```csharp
using Xena.Ubl21;
using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.Documents;

var invoice = new InvoiceType
{
    ID = "INV-2026-001",
    IssueDate = new IssueDateType(new DateOnly(2026, 12, 31)),
    AccountingSupplierParty = new SupplierPartyType(),
    AccountingCustomerParty = new CustomerPartyType(),
    LegalMonetaryTotal = new MonetaryTotalType
    {
        PayableAmount = new PayableAmountType(10m) { CurrencyID = "EUR" },
    },
};

invoice.InvoiceLine.Add(new InvoiceLineType
{
    ID = "1",
    Item = new ItemType { Name = "Pen" },
    LineExtensionAmount = new LineExtensionAmountType(10m) { CurrencyID = "EUR" },
});

string xml = Ubl21Marshaller.Invoice().WriteToString(invoice);
```

A document that is not valid by its schema is not written: `UblWriteException` lists the errors. Set `UseSchema = false` on the marshaller to read or write without the schemas.

## Validation

```csharp
var marshaller = Ubl21Marshaller.Invoice();

// The XML of a file, a stream or a DOM node
foreach (var error in marshaller.Validate("invoice.xml"))
{
    Console.WriteLine(error);   // Error at 12:6: The element 'Invoice' ... has invalid child element ...
}

// An object, as it would be written
IReadOnlyList<UblValidationError> errors = marshaller.Validate(invoice);
```

Reading a document that is not valid throws a `UblReadException` whose `Errors` are the errors of the validation.
The schemas are compiled once per document type and shared by all marshallers (`Ubl21Schemas.Instance`).
Warnings (such as of an extension in a namespace the schemas do not know) are in the list too, with `Severity` `Warning`.

## Marshallers

`Ubl21Marshaller` has one method per document (`Invoice()`, `CreditNote()`, `Order()`, `DespatchAdvice()`…) that makes a new marshaller. A marshaller reads from a file, a `Stream`, a `TextReader`, an `XmlReader`, bytes, a string or a DOM node, and writes to the same, to a string or to an `XmlDocument`. Its settings:

| Setting | Default | |
|---|---|---|
| `UseSchema` | `true` | Validate on read and write |
| `Indent` | `true` | Indent the XML written |
| `Encoding` | UTF-8 (no BOM) | Encoding of the bytes and files written |
| `Namespaces` | the document's namespace as default, `cac`, `cbc`, `ext` | Namespaces declared on the root element |

```csharp
var marshaller = Ubl21Marshaller.Invoice();
marshaller.Namespaces.Add(new("aife", "urn:AIFE:Facture:Extension"));   // declare an extension's prefix on the root
```

A document of any type:

```csharp
UblObject document = Ubl21Marshaller.ReadAny("document.xml");
if (document is OrderType order) { /* ... */ }

UblDocumentType? type = Ubl21DocumentTypes.FromRootElement("Invoice", "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2");
foreach (var t in Ubl21DocumentTypes.All) { Console.WriteLine($"{t.LocalName} {t.Schema}"); }
```

An XML Signature on its own (such as a detached signature) and the content of the UBL signature extension have their own marshallers: `Ubl21Marshaller.XmlSignature()` and `Ubl21Marshaller.DocumentSignatures()`.

## Extensions

The content of a UBL extension is an `XmlElement`:

```csharp
var document = new XmlDocument();
var extension = document.CreateElement("aife", "FactureExtension", "urn:AIFE:Facture:Extension");

invoice.UBLExtensions = new UBLExtensionsType();
invoice.UBLExtensions.UBLExtension.Add(new UBLExtensionType { ExtensionContent = new ExtensionContentType { Any = extension } });
```

## Invoice and credit note

```csharp
using Xena.Ubl21.Helpers;

CreditNoteType creditNote = Ubl21InvoiceHelper.CloneToCreditNote(invoice);   // InvoiceLine -> CreditNoteLine, InvoicedQuantity -> CreditedQuantity…
InvoiceType again = Ubl21CreditNoteHelper.CloneToInvoice(creditNote);
```

No value or sign is changed. `UblConverter.Convert<T>` does the same for any two types, member by member of the same name.

## Code lists

```csharp
using Xena.Ubl21.CodeLists;

CurrencyCode? czk = CurrencyCodes.FromCodeOrNull("CZK");
Console.WriteLine(czk?.GetName());                        // Czech Koruna
Console.WriteLine(CurrencyCode.EUR.GetCode());            // EUR

CodeListEntry kg = Ubl21CodeLists.UnitOfMeasureCode.Find("KGM")!;
Console.WriteLine($"{kg.Name} {kg["symbol"]}");           // kilogram kg

bool known = Ubl21CodeLists.PaymentMeansCode.Contains("58");
var airports = Ubl21CodeLists.PortCodesOf(PortFunction.Air);   // UN/LOCODE, 88,505 locations
```

Every list has an enum (a list of more than 4,000 codes, the UN/LOCODE port codes, only its data) and a `CodeList` with its identification (`Info`: version, agency, URIs) and every column of every row. The data is read when a list is first used.

## Peppol Tax Data Documents

A Tax Data Document (TDD) is what a Peppol access point reports to a tax authority about an invoice or credit note it sent or received (continuous transaction control, e-reporting). It is an XML document of its own (`TaxData`), built of UBL 2.1 components. Each kind has its package, a .NET port of the TDD libraries of Philip Helger ([peppol-vida](https://github.com/phax/peppol-vida), [peppol-sk](https://github.com/phax/peppol-sk), [peppol-om](https://github.com/phax/peppol-om), [peppol-uae](https://github.com/phax/peppol-uae)):

| Package | TDD | XML namespace | Classes | Rule sets |
|---|---|---|---|---|
| Xena.Ubl21.Tdd.Vida | Peppol ViDA (VAT in the Digital Age) pilot | `urn:peppol:schema:vida-taxdata:1.0` | `Xena.Ubl21.Tdd.Vida.V110` (TDD 1.1.0), `.V100` (TDD 1.0.0) | `vida-1.0.0`, `vida-1.1.0` |
| Xena.Ubl21.Tdd.Sk | Slovak Republic | `urn:peppol:schema:sk-taxdata:1.0` | `Xena.Ubl21.Tdd.Sk.V10` | `sk-1.0.0`, `sk-1.1.0` |
| Xena.Ubl21.Tdd.Om | Oman | `urn:peppol:schema:om-taxdata:1.0` | `Xena.Ubl21.Tdd.Om.V10` | `om-1.0.0`, `om-1.0.1`, `om-1.0.2` (from 1 February 2027) |
| Xena.Ubl21.Tdd.Uae | United Arab Emirates | `urn:peppol:schema:taxdata:1.0` | `Xena.Ubl21.Tdd.Uae.V10` | `uae-1.0.0` … `uae-1.0.5` |

They share **Xena.Ubl21.Tdd**: a `TddRuleSet` validates a TDD first by its XML schema and then, if the schema finds no error, by the official Schematron files of OpenPeppol (for ViDA and Slovakia with the EN 16931 and Peppol rules adapted to the TDD), run by [Xena.Schematron](https://github.com/vrbyjimmy/Xena.Schematron). The files are embedded unchanged.

```bash
dotnet add package Xena.Ubl21.Tdd.Vida --version 1.1.0   # or .Sk, .Om, .Uae
```

```csharp
using Xena.Ubl21.Tdd;
using Xena.Ubl21.Tdd.Vida;

// Read (validated by the schema of the TDD 1.1.0)
Xena.Ubl21.Tdd.Vida.V110.TaxDataType tdd = ViDATdd110Marshaller.TaxData().Read("tdd.xml");
Console.WriteLine(ViDATddCodes.ReporterRoleOf(tdd.ReporterRole?.Value));        // Sender
Console.WriteLine(tdd.ReportedTransaction[0].ReportedDocument!.ID!.Value);      // INV-2025-0046

// Validate by the schema and the Schematron rules in force today (or ViDATddRules.V110, ViDATddRules.Get("vida-1.1.0"))
TddValidationResult result = ViDATddRules.InForce().Validate("tdd.xml");
Console.WriteLine(result.IsValid);
foreach (var error in result.SchemaErrors)
{
    Console.WriteLine(error);
}
foreach (var failure in result.Failures)
{
    Console.WriteLine($"{failure.Id} {failure.Severity} {failure.Location}: {failure.Text}");
}

// A TDD made in code is validated the same way, and written by its marshaller
result = ViDATddRules.V110.Validate(tdd);
string xml = ViDATdd110Marshaller.TaxData().WriteToString(tdd);
```

*   `…Rules.All` lists the rule sets of a kind, the oldest first; a `Deprecated` one is replaced by a newer version and kept to validate older documents. `InForce(day)` takes the newest one that is not deprecated and whose `ValidFrom` (if any) has come.
*   `TddValidationResult` has the errors of the XML schema (`SchemaErrors`), the result of each Schematron file (`SchematronResults`, with SVRL by `ToSvrl()`), all their `Failures`, `Errors` and `Warnings`, and `IsValid`.
*   The code lists of a TDD are enums (`ViDATddReporterRole`, `UaeTddDocumentScope`…); `…Codes` converts them to and from their codes (`ViDATddReporterRole.Sender.Code()` is `C2`, `UaeTddCodes.DocumentScopeOf("IP")` is `InternationalPeppol`).
*   Each TDD has its marshaller as UBL documents have theirs (`SkTdd10Marshaller.TaxData()`, `OmTdd10Marshaller.TaxData()`, `UaeTdd10Marshaller.TaxData()`), with the schemas of the TDD and of UBL 2.1 embedded (`…TddSchemas.Instance`).
*   ViDA TDD 1.0.0 and 1.1.0 have their own classes, as their schemas differ (1.1.0 adds the required `TransmissionUUID`); the Slovak rules 1.0.0 and 1.1.0 share one schema, so do the Oman and the UAE rule sets.

### Building a TDD of an invoice or credit note

Each package has a builder that makes the TDD of a UBL 2.1 invoice or credit note, as the builders of phax do, for the current version of each TDD: ViDA pilot TDD 1.1.0, Slovak TDD 1.1.0, Oman TDD 1.0 and UAE TDD 1.0. The deprecated versions (ViDA 1.0.0, Slovak 1.0.0) are read, written and validated only.

| Builder | Makes | Reported transaction |
|---|---|---|
| `ViDATdd110Builder` (`Xena.Ubl21.Tdd.Vida.Builders`) | ViDA pilot TDD 1.1.0 | `ViDATdd110ReportedTransactionBuilder`: the document, its parties, VAT breakdown, totals and lines; the UUID of the reported document by `ViDAInvoiceUuid` (seller VAT identifier, type, number, date) |
| `SkTdd110Builder` (`Xena.Ubl21.Tdd.Sk.Builders`) | Slovak TDD 1.1.0 | `SkTdd110ReportedTransactionBuilder`: as ViDA, plus payment means (direct debit mandates), tax point date, buyer legal registration; the UUID of the seller's endpoint, type, number and date |
| `OmTdd10Builder` (`Xena.Ubl21.Tdd.Om.Builders`) | Oman TDD 1.0 | `OmTdd10ReportedTransactionBuilder`: the header fields, the totals and the source document; `OmInvoiceUuid` makes the invoice UUID of Oman when the invoice has none |
| `UaeTdd10Builder` (`Xena.Ubl21.Tdd.Uae.Builders`) | UAE TDD 1.0 | `UaeTdd10ReportedTransactionBuilder`: the header fields, the totals (BTAE-20 of the custom content too) and the source document |

```csharp
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Vida;
using Xena.Ubl21.Tdd.Vida.Builders;

var invoice = Ubl21Marshaller.Invoice().Read("invoice.xml");
var tdd = new ViDATdd110Builder
{
    TaxDataTypeCode = ViDATddTaxDataTypeCode.Submit,
    DocumentScope = ViDATddDocumentScope.IntraCommunity,
    ReporterRole = ViDATddReporterRole.Receiver,
    TaxAuthorityId = "DK",
    ReportingParty = PeppolParticipantId.WithDefaultScheme("9913:dk12345674"),
    ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:tax-dk"),
    ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:my-access-point"),
}.WithReportedTransaction(t =>
{
    t.InitFromInvoice(invoice);                       // or InitFromCreditNote, or set each field
    t.TransmissionUuid = "61fa4ea4-7d1e-42de-8c28-4ff6ffff1e73";
}).BuildOrThrow();                                    // or Build(): null when a required field is missing

TddValidationResult result = ViDATddRules.V110.Validate(tdd);
string xml = ViDATdd110Marshaller.TaxData().WriteToString(tdd);
```

*   A builder checks the required fields first (a tax currency equal to the document currency is dropped, as it adds nothing): `Build()` returns `null` and `BuildOrThrow()` throws a `TddBuildException` when one is missing or invalid. The messages go to the builder's `Log` (a `TddBuildLog`, whose listener can write them as they come); `IsEveryRequiredFieldSet(log)` checks without building.
*   The parts (`WithReportedTransaction`, `AddDocumentLine`, `WithTaxTotalDocumentCurrency`, `AddAllowanceCharge`, `WithItem`…) are built by their own builders, which share the log of their parent; a part with a missing field is left out and logged, and its parent then fails too (no TDD is made without a line, an allowance, a VAT breakdown… that was asked for); a part that only adds information (a payment means, a billing reference, a commodity classification) is left out with a warning, as by phax.
*   `PeppolParticipantId` is a Peppol participant identifier (`iso6523-actorid-upis::0242:000000`), checked as Peppol requires; the receiving party and the reporter's representative must be of the scheme `0242`.
*   The header gets a random UUID (where the TDD has one) and the current date and time; times are written with milliseconds at most, with their offset if they have one.
*   As in phax, the ViDA builder writes no payment means and no tax point date of the reported document; the price base quantity of a ViDA line has no unit. The Oman builder also writes the buyer's tax scheme (`BuyerTaxSchemeId`, taken from the invoice), which the Oman rules 1.0.2 require.

The tests build a TDD of every invoice and credit note of the phax tests and validate it by the rules of its version; the ViDA TDDs made of the source documents of the [OpenPeppol ViDA pilot testing](https://github.com/OpenPEPPOL/vida-pilot-testing) equal its sample TDDs.

The tests read, write and compare every TDD test file of the four phax libraries and of [phive-rules](https://github.com/phax/phive-rules), and validate each by the rules of its version: the good ones without an error, the bad ones (`bad-ibr-tdd-36.xml`…) with the error of their name.

## Limits

*   `decimal` holds 28 significant digits: a value with more is rounded. Times keep 7 digits of a second's fraction.
*   Whitespace alone between the elements of a mixed content (some XML Signature and XAdES types) is layout: it is not kept.

## Namespaces of the classes

| XML namespace | Prefix | C# namespace |
|---|---|---|
| the 65 documents (`…:Invoice-2`, `…:Order-2`…) | | `Xena.Ubl21.Documents` |
| CommonAggregateComponents-2 | `cac` | `Xena.Ubl21.CommonAggregateComponents` |
| CommonBasicComponents-2 | `cbc` | `Xena.Ubl21.CommonBasicComponents` |
| CommonExtensionComponents-2 | `ext` | `Xena.Ubl21.CommonExtensionComponents` |
| CommonSignatureComponents-2 | `sig` | `Xena.Ubl21.CommonSignatureComponents` |
| SignatureAggregateComponents-2 | `sac` | `Xena.Ubl21.SignatureAggregateComponents` |
| SignatureBasicComponents-2 | `sbc` | `Xena.Ubl21.SignatureBasicComponents` |
| UnqualifiedDataTypes-2, QualifiedDataTypes-2 | `udt`, `qdt` | `Xena.Ubl21.UnqualifiedDataTypes`, `Xena.Ubl21.QualifiedDataTypes` |
| UN/CEFACT core component types | `ccts-cct` | `Xena.Ubl21.CoreComponentTypes` |
| XML Signature | `ds` | `Xena.Ubl21.XmlDsig` |
| XAdES 1.3.2, 1.4.1 | `xades`, `xades141` | `Xena.Ubl21.XAdES132`, `Xena.Ubl21.XAdES141` |

A class is named as its schema type (`InvoiceType`, `PartyType`, `IDType`), a property as its element (`AccountingSupplierParty`). A property that would have the name of its class gets `Element` added (`PriceType.PriceTypeElement`). The types of XML Signature and XAdES whose content is a repeated choice or mixed (`KeyInfoType`, `X509DataType`, `TransformType`…) keep their content in order in a list `Content` of `XmlChoiceItem` (name and value), `XmlElement` (wildcards) and text.

## Examples

The project [Xena.Ubl21.Examples](https://github.com/vrbyjimmy/Xena.Ubl21/blob/main/Xena.Ubl21.Examples/Examples.cs) has the examples above as code you can run (`dotnet run --project Xena.Ubl21.Examples`); the tests run each of them. [TddExamples.cs](https://github.com/vrbyjimmy/Xena.Ubl21/blob/main/Xena.Ubl21.Examples/TddExamples.cs) reads and validates a ViDA TDD and makes a UAE TDD in code.

## Building

```bash
dotnet build
dotnet test
```

The classes and code lists are generated, and committed. To make them again (from the OASIS distribution, downloaded and checked by its SHA-256):

```bash
tools/get-sources.sh
dotnet run --project tools/Xena.Ubl.CodeGen -- tools/ubl21.codegen.json
dotnet run --project tools/Xena.Ubl.CodeGen -- tools/ubl21-codelists.codegen.json
for tdd in tdd-vida-100 tdd-vida-110 tdd-sk tdd-om tdd-uae; do
  dotnet run --project tools/Xena.Ubl.CodeGen -- tools/$tdd.codegen.json
done
```

The TDD schemas (folder `Schemas` of each TDD project) and rules (folder `Rules`) are committed as published; the generator reads the UBL 2.1 schemas they are built on from `tools/schemas`.

## License

Apache License 2.0, see [LICENSE](https://github.com/vrbyjimmy/Xena.Ubl21/blob/main/LICENSE). The UBL schemas and code lists are Copyright OASIS Open, the XML Signature schema W3C and the XAdES schemas ETSI, under their own terms. The TDD schemas and Schematron rules of OpenPeppol state no licence and are bundled unchanged, naming their origin; the EN 16931 rules adapted to the ViDA and Slovak TDDs come from CEN, whose rules are licensed under the [EUPL 1.2](https://github.com/vrbyjimmy/Xena.Ubl21/blob/main/LICENSE-EUPL-1.2.txt). See [NOTICE](https://github.com/vrbyjimmy/Xena.Ubl21/blob/main/NOTICE) (in the packages too).
