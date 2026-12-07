# AppendRangeExpr \(class\)
**Namespace:** `linq`

A query expression which appends a collection of values to the end of the query\.





## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.next, this.end, this.col)|Initializes a new append expression.   |



## Instance Members:
|Name|Summary|
|---------|---------|
|exec\(\)|Gets the next item, first from the previous expression and then from the appended collection, or the end sentinel if there are no more items\.|
|col||
|colIt||
|end||
|next||


## Static Members:
|Name|Summary|
|---------|---------|
