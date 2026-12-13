# SelectExpr \(class\)
**Namespace:** `linq`

A query expression which projects each item into a new form\.




## [Constructors](/doc/libraries/linq/internal/SelectExpr/funcs/SelectExpr.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end, this.d)`|Initializes a new select expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|[func exec()](/doc/libraries/linq/internal/SelectExpr/funcs/SelectExpr.exec.md)|Gets the next projected item, or the end sentinel if there are no more items\.|
|`const d`|The projection function\.|
|`const end`|The sentinel value which marks the end of the query\.|
|`const next`|The previous expression in the chain\.|


## Static Members:
_This class does not define public static members._
