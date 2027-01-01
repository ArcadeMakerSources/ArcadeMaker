# Query\.toDictionary \(Function\)
**Instance Function Of:** [linq::Query](/doc/libraries/linq/Query/Query.md)

### toDictionary\(keySelector\)
Executes the query and returns a `std::Dictionary` of the results, using the given key selector\.


**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|keySelector|No|A function that receives an element and returns its key\.|


### toDictionary\(keySelector, valSelector?\)
Executes the query and returns a `std::Dictionary` of the results, using the given key selector and value selector\.



**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|keySelector|No|A function that receives an element and returns its key\.|
|valSelector|Yes|A function that receives an element and returns its value\.|


