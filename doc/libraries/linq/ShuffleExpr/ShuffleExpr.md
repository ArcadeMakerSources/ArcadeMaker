# ShuffleExpr \(class\)
**Namespace:** `linq`

A query expression which randomizes the order of the items\.





## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.next, this.end)|Initializes a new shuffle expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|exec\(\)|Gets a random item out of the items not yet returned, or the end sentinel if there are no more items\. On the first call, all of the items are loaded\.|
|loadBuffer\(\)|Reads all of the items from the previous expression into the buffer\.|
|blen|The number of items left in the buffer\.|
|buffer|The list of items not yet returned\. Null until the first execution\.|
|end|The sentinel value which marks the end of the query\.|
|next|The previous expression in the chain\.|


## Static Members:
_This class does not define public static members._
