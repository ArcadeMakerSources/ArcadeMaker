# OrderByExpr \(class\)
**Namespace:** `linq`

A query expression which sorts the items in ascending order\.







## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.next, this.end, this.d, this.comparer?)|Initializes a new order-by expression.    |



## Instance Members:
|Name|Summary|
|---------|---------|
|exec\(\)|Gets the next item in sorted order, or the end sentinel if there are no more items\. On the first call, all of the items are loaded and sorted\.|
|comparer||
|d||
|end||
|i||
|next||
|orderedLs||


## Static Members:
|Name|Summary|
|---------|---------|
