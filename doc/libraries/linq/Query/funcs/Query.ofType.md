# Query\.ofType \(Function\)
**Instance Function Of:** [linq::Query](/doc/libraries/linq/Query/Query.md)

### ofType\(type\)
Filters the items of the query, keeping only items of the given type / primitive\.
Example 1: `const enemies = q(gameObjects).ofType(<obj_enemy>).toList()`\.
Example 2: `const numbers = q(inputs).ofType(Primitive._number).toList()`\.


**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|type|No|The type to keep\. Either a std::Type or a std::Primitive value\.|


