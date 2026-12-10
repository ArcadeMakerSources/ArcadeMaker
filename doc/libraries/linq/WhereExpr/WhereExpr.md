# WhereExpr \(class\)
**Namespace:** `linq`

A query expression which filters items by a condition\.




## Constructors:
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end, this.d)`|Initializes a new where expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|`func exec()`|Gets the next item that matches the condition, or the end sentinel if there are no more items\.|
|`var d`|The condition function\.|
|`var end`|The sentinel value which marks the end of the query\.|
|`var next`|The previous expression in the chain\.|


## Static Members:
_This class does not define public static members._
