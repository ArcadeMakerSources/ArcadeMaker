# Query\.first \(Function\)
**Instance Function Of:** [linq::Query](/doc/libraries/linq/Query/Query.md)

### first\(\)
Gets the first item of the query\. Throws an `Exception` if the query is empty\.

**Parameters:**
_This overload is parameterless._

### first\(d\)
Gets the first item that matches a condition\. Throws an `Exception` if no item matches\.


**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|d|No|A function that receives an item and returns whether it matches\.|


