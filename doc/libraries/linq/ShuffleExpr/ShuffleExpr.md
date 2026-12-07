# ShuffleExpr \(class\)
**Namespace:** `linq`

A query expression which randomizes the order of the items\.





## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.next, this.end)|Initializes a new shuffle expression.  |



## Instance Members:
|Name|Summary|
|---------|---------|
|exec\(\)|Gets a random item out of the items not yet returned, or the end sentinel if there are no more items\. On the first call, all of the items are loaded\.|
|loadBuffer\(\)|Reads all of the items from the previous expression into the buffer\.|
|blen||
|buffer||
|end||
|next||


## Static Members:
|Name|Summary|
|---------|---------|
