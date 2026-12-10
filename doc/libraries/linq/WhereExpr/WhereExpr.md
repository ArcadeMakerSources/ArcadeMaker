# WhereExpr \(class\)
**Namespace:** `linq`

A query expression which filters items by a condition\.




## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.next, this.end, this.d)|Initializes a new where expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|exec\(\)|Gets the next item that matches the condition, or the end sentinel if there are no more items\.|
|d|The condition function\.|
|end|The sentinel value which marks the end of the query\.|
|next|The previous expression in the chain\.|


## Static Members:
_This class does not define public static members._
