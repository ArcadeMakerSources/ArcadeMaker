# SelectExpr \(class\)
**Namespace:** `linq`

A query expression which projects each item into a new form\.




## Constructors:
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end, this.d)`|Initializes a new select expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|`func exec()`|Gets the next projected item, or the end sentinel if there are no more items\.|
|`var d`|The projection function\.|
|`var end`|The sentinel value which marks the end of the query\.|
|`var next`|The previous expression in the chain\.|


## Static Members:
_This class does not define public static members._
