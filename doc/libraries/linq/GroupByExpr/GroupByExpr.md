# GroupByExpr \(class\)
**Namespace:** `linq`

A query expression which groups the items by a key\.






## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.next, this.end, this.keySel)|Initializes a new group-by expression.   |



## Instance Members:
|Name|Summary|
|---------|---------|
|exec\(\)|Gets the next `Group`, or the end sentinel if there are no more groups\. On the first call, all of the items are loaded and grouped\.|
|group\(\)|Reads all of the items from the previous expression and distributes them into groups by key\.|
|end||
|groups||
|i||
|keySel||
|next||


## Static Members:
|Name|Summary|
|---------|---------|
