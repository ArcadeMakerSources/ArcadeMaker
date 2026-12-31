# Query\.sequenceEquals \(Function\)
**Instance Function Of:** [linq::Query](/doc/libraries/linq/Query/Query.md)

### sequenceEquals\(seq\)
Determines whether the given sequence equals the queried one, using the default comparison\.


**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|seq|No|A sequence of values to compare to the queried sequence\.|


### sequenceEquals\(seq, comparer?\)
Determines whether the given sequence equals the queried one by comparing their elements by using a specified comparer\.



**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|seq|No|A sequence of values to compare to the queried sequence\.|
|comparer|Yes|A function that gets 2 items and returns `0` or `true` if they are equal\. If `null` is received, the default comparison is used\.|


