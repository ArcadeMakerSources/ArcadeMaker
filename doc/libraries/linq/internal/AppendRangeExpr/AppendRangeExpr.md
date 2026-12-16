# AppendRangeExpr \(class\)
**Namespace:** `linq`

A query expression which appends a collection of values to the end of the query\.





## [Constructors](/doc/libraries/linq/internal/AppendRangeExpr/funcs/AppendRangeExpr.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end, this.col)`|Initializes a new append expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|[func exec()](/doc/libraries/linq/internal/AppendRangeExpr/funcs/AppendRangeExpr.exec.md)|Gets the next item, first from the previous expression and then from the appended collection, or the end sentinel if there are no more items\.|
|`const col`|The collection of values to append\.|
|`var colIt`|The iterator of the appended collection\. Null until the previous expression is exhausted\.|
|`const end`|The sentinel value which marks the end of the query\.|
|`const next`|The previous expression in the chain\.|


## Static Members:
_This class does not define public static members._
