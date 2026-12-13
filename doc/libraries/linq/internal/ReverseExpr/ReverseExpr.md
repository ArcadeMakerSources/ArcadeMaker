# ReverseExpr \(class\)
**Namespace:** `linq`

A query expression which reverses the order of the items\.





## [Constructors](/doc/libraries/linq/internal/ReverseExpr/funcs/ReverseExpr.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end)`|Initializes a new reverse expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|[func exec()](/doc/libraries/linq/internal/ReverseExpr/funcs/ReverseExpr.exec.md)|Gets the next item in reversed order, or the end sentinel if there are no more items\. On the first call, all of the items are loaded\.|
|[func loadBuffer()](/doc/libraries/linq/internal/ReverseExpr/funcs/ReverseExpr.loadBuffer.md)|Reads all of the items from the previous expression into the buffer\.|
|`var buffer`|The list of loaded items\. Null until the first execution\.|
|`const end`|The sentinel value which marks the end of the query\.|
|`var i`|The index of the next item to return\.|
|`const next`|The previous expression in the chain\.|


## Static Members:
_This class does not define public static members._
