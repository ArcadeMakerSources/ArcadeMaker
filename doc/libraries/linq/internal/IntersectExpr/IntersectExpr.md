# IntersectExpr \(class\)
**Namespace:** `linq`

A query expression which keeps only the items that also appear in another collection\.




## [Constructors](/doc/libraries/linq/internal/IntersectExpr/funcs/IntersectExpr.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end, this.other)`|Initializes a new intersect expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|[func exec()](/doc/libraries/linq/internal/IntersectExpr/funcs/IntersectExpr.exec.md)|Gets the next item that also appears in the other collection, or the end sentinel if there are no more items\.|
|`const end`|The sentinel value which marks the end of the query\.|
|`const next`|The previous expression in the chain\.|
|`const other`|The collection to intersect with\. After construction it holds the values of the collection, without duplicates\.|


## Static Members:
_This class does not define public static members._
