# SelectExpr \(class\)
**Namespace:** `linq`

A query expression which projects each item into a new form\.




## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.next, this.end, this.d)|Initializes a new select expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|exec\(\)|Gets the next projected item, or the end sentinel if there are no more items\.|
|d|The projection function\.|
|end|The sentinel value which marks the end of the query\.|
|next|The previous expression in the chain\.|


## Static Members:
_This class does not define public static members._
