# WhereExpr \(class\)
**Namespace:** `linq`

A query expression which filters items by a condition\.




## [Constructors](/doc/libraries/linq/internal/WhereExpr/funcs/WhereExpr.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end, this.d)`|Initializes a new where expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|[func exec()](/doc/libraries/linq/internal/WhereExpr/funcs/WhereExpr.exec.md)|Gets the next item that matches the condition, or the end sentinel if there are no more items\.|
|`const d`|The condition function\.|
|`const end`|The sentinel value which marks the end of the query\.|
|`const next`|The previous expression in the chain\.|


## Static Members:
_This class does not define public static members._
