# JoinExpr \(class\)
**Namespace:** `linq`

A query expression which correlates items with the items of another collection, based on matching keys\.







## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.next, this.end, this.range2, this.selector1, this.selector2, this.resultSel)|Initializes a new join expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|exec\(\)|Gets the next joined result, or the end sentinel if there are no more items\.|
|end|The sentinel value which marks the end of the query\.|
|next|The previous expression in the chain\.|
|range2|The collection to join with\.|
|resultSel|A function that returns the result for a matching pair of items\.|
|selector1|A function that returns the key of an item of the query\.|
|selector2|A function that returns the key of an item of the joined collection\.|


## Static Members:
_This class does not define public static members._
