# XML/JSON Shredding

**HiperSpace** is a storage technology that presents information to users and applications *as if* 
it was stored as an in-memory *graph* of elements with arbitrarily complex linkage between them, and transparent (*lazy*) 
loading of other elements *as needed*.  Behind the presentation of elements, the element is shredded into *key* and *value* 
components that are stored in the underlying hiperspace.

**Hiperspace** *keys* can be any structure of objects that an unambiguously serialized to a protobuf buffer, including
nested structures and lists.

**XML** and **JSON** documents are examples of models that can be mapped to **Hiperspace** directly using standard *Serialization* libraries without transformation.
The **XML/JSON** are shredded into *keys* and *values* in the same way as any other element


## ISO20022 Payment example

`ISO20022.Pain.Document` is a SWIFT document, that (for *payments*) includes `CstmrCdtTrfInitn` of *segment* type 
`ISO20022.Pain001001.CustomerCreditTransferInitiationV12` within its key. 

`ISO20022.Pain001001.CustomerCreditTransferInitiationV12` is *keyed* by `GrpHdr` of type `ISO20022.Pain001001.GroupHeader114` 
which is itself *keyed* by `MsgId`. `ISO20022.Pain001001.GroupHeader114` has structured propertiers that are serialised as its value.

*Segment* `ISO20022.Pain001001.CustomerCreditTransferInitiationV12` has a collection `PmtInf` of *segment* type `ISO20022.Pain001001.PaymentInstruction44` 
which inheits the owner key, adding `PmtInfId` as a key within parent, a set of values and a collection of `CdtTrfTxInf` with *segment* type 
`ISO20022.Pain001001.CreditTransferTransaction61`.

`ISO20022.Pain001001.CreditTransferTransaction61` inherits the key from its owner and adds `PmtId` (which is a structured value element).

When deserialized from XML the above structures are created transparently, when serialized to XML the nested elements are loaded transparently 
from **Hiperspace**

---

### Worked example

![Diagram](XML-Shredding.svg)

1. `Document` is created, but only 'Message-Id' is stored for the element.
1. `CreditTransferTransaction` is created, but only 'Message-Id' is stored for the element.
1. `GroupHeader` is created with *key* and *value*, but references to `GroupHeader` only include the *key*.
1. `PaymentInstruction` is a *segment* and inherits **owner** *key* from parent with values and Debitter references
1. `CreditTransferTransaction` is a *segment* and inherits **owner** *key* from parent with values and Creditor references.
    1. This *segment* includes an alternate index to Search by `PmtId` directly

From a user perspective the **XML** document does not change, but internally it is shredded into elements that are shredded 
into *keys and values*.  Hiperspace can be used as a document store, **OR** as a database of parts as needed.  The [pain readme.md](https://github.com/channell/Hiperspace.ISO20022/blob/main/pain/readme.md) 
includes exmaples for querying the details directly.

---

## Multi-model access without change

For SWIFT payments, or any other document type within the [ISO20022](https://www.iso20022.org/),  [Hiperspace.ISO20022](https://www.nuget.org/packages/Hiperspace.ISO20022) can be used as an XML document store,
**OR** as a Domain-specific database, **OR** as Graph of related *Nodes* and *Edges* **OR** as an *Cube* of *Dimensions* {Party, Account, Bank}
with *Facts* {CreditTransfer, etc} **OR** a combination of the all-of-the-above, without transformation.

---

## space usage

JSON encoding of the SWIFT document consumes 58% of the space of XML encoding, and Hiperspace (including indexes) consumes 22% of the space of XML.

Hiperspace achieves space reduction due to [Protocol Buffers](https://protobuf.dev/) encoding 

```mermaid
xychart
    title "Space usage"
    x-axis [xml, json, Hiperspace]
    y-axis "Bytes" 0--> 3500
    bar [3392, 1995, 761]
```