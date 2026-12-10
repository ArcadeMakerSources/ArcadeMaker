# OrderByExpr \(class\)
**Namespace:** `linq`

A query expression which sorts the items in ascending order\.







## Constructors:
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end, this.d, this.comparer?)`|Initializes a new order-by expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|`func exec()`|Gets the next item in sorted order, or the end sentinel if there are no more items\. On the first call, all of the items are loaded and sorted\.|
|`var comparer`|A custom comparison function, or null to use the default comparison\.|
|`var d`|A function that returns the value to sort by for an item\.|
|`var end`|The sentinel value which marks the end of the query\.|
|`var i`|The index of the next item to return\.|
|`var next`|The previous expression in the chain\.|
|`var orderedLs`|The list of sorted key\-value pairs\. Null until the first execution\.|


## Static Members:
_This class does not define public static members._
