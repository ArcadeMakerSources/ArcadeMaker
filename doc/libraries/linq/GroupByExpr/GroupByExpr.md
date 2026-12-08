# GroupByExpr \(class\)
**Namespace:** `linq`

A query expression which groups the items by a key\.






## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.next, this.end, this.keySel)|Initializes a new group-by expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|exec\(\)|Gets the next `Group`, or the end sentinel if there are no more groups\. On the first call, all of the items are loaded and grouped\.|
|group\(\)|Reads all of the items from the previous expression and distributes them into groups by key\.|
|end|The sentinel value which marks the end of the query\.|
|groups|The list of groups\. Null until the first execution\.|
|i|The index of the next group to return\.|
|keySel|A function that returns the key of an item\.|
|next|The previous expression in the chain\.|


## Static Members:
_This class does not define public static members._
