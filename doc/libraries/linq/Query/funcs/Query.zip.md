# Query\.zip \(Function\)
**Instance Function Of:** [linq::Query](/doc/libraries/linq/Query/Query.md)

### zip\(collections, projector\)
Merges multiple sequences element\-by\-element into a single sequence of projected values, stopping as soon as the shortest input sequence runs out of elements\.
Example:
```
const words   = ["one", "two", "three"]
const symbols = ["I", "II", "III"]
const formatted = q(words).zip([symbols], func(word, symbol) => word + " : " + symbol)
```



**Parameters:**
|Name|Nullable|Description|
|---------|---------|---------|
|collections|No|an std::Array containing collections of values\.|
|projector|No|A function that receives x items, where x is the number of the given collections, and returns a value\.|


