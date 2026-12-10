# JoinExpr \(class\)
**Namespace:** `linq`

A query expression which correlates items with the items of another collection, based on matching keys\.







## Constructors:
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end, this.range2, this.selector1, this.selector2, this.resultSel)`|Initializes a new join expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|`func exec()`|Gets the next joined result, or the end sentinel if there are no more items\.|
|`var end`|The sentinel value which marks the end of the query\.|
|`var next`|The previous expression in the chain\.|
|`var range2`|The collection to join with\.|
|`var resultSel`|A function that returns the result for a matching pair of items\.|
|`var selector1`|A function that returns the key of an item of the query\.|
|`var selector2`|A function that returns the key of an item of the joined collection\.|


## Static Members:
_This class does not define public static members._
