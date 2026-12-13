# Query\.join \(Function\)
**Instance Function Of:** [linq::Query](/doc/libraries/linq/Query/Query.md)

### join\(range, sel1, sel2, resultSel\)
Correlates the items of the query with the items of another collection, based on matching keys\.





**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|range|No|The collection to join with\.|
|sel1|No|A function that receives an item of the query and returns its key\.|
|sel2|No|A function that receives an item of the given collection and returns its key\.|
|resultSel|No|A function that receives a matching pair of items \(one from each collection\) and returns the result\.|


