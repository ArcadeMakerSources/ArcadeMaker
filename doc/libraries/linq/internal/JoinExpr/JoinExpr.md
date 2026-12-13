# JoinExpr \(class\)
**Namespace:** `linq`

A query expression which correlates items with the items of another collection, based on matching keys\.







## [Constructors](/doc/libraries/linq/internal/JoinExpr/funcs/JoinExpr.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end, this.range2, this.selector1, this.selector2, this.resultSel)`|Initializes a new join expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|[func exec()](/doc/libraries/linq/internal/JoinExpr/funcs/JoinExpr.exec.md)|Gets the next joined result, or the end sentinel if there are no more items\.|
|`const end`|The sentinel value which marks the end of the query\.|
|`const next`|The previous expression in the chain\.|
|`const range2`|The collection to join with\.|
|`const resultSel`|A function that returns the result for a matching pair of items\.|
|`const selector1`|A function that returns the key of an item of the query\.|
|`const selector2`|A function that returns the key of an item of the joined collection\.|


## Static Members:
_This class does not define public static members._
