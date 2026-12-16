# Query\.orderBy \(Function\)
**Instance Function Of:** [linq::Query](/doc/libraries/linq/Query/Query.md)

### orderBy\(d\)
Sorts the items of the query in ascending order, using the default comparison\.


**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|d|No|A function that receives an item and returns the value to sort by\.|


### orderBy\(d, comparer?\)
Sorts the items of the query in ascending order, using a custom comparer\.



**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|d|No|A function that receives an item and returns the value to sort by\.|
|comparer|Yes|A function that receives two sort values and returns a number which is negative, zero or positive\. If null, the default comparison is used\.|


