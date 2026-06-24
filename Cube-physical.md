# Cube-physical
```mermaid
classDiagram
    class ISO20022.Cube.FX_Close {
        # Ccy  : String
        + Rate  : Decimal
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Cube.FX_Close
Closing prices used form Cube aggregation. NB should include home currency with a rate 1.0m

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Ccy|String||||
|+|Rate|Decimal||||

