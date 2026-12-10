# IntersectExpr \(class\)
**Namespace:** `linq`

A query expression which keeps only the items that also appear in another collection\.




## Constructors:
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end, this.other)`|Initializes a new intersect expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|`func exec()`|Gets the next item that also appears in the other collection, or the end sentinel if there are no more items\.|
|`var end`|The sentinel value which marks the end of the query\.|
|`var next`|The previous expression in the chain\.|
|`var other`|The collection to intersect with\. After construction it holds the values of the collection, without duplicates\.|


## Static Members:
_This class does not define public static members._
