# GroupByExpr \(class\)
**Namespace:** `linq`

A query expression which groups the items by a key\.






## [Constructors](/doc/libraries/linq/internal/GroupByExpr/funcs/GroupByExpr.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.next, this.end, this.keySel)`|Initializes a new group-by expression.|



## Instance Members:
|Name|Summary|
|---------|---------|
|[func exec()](/doc/libraries/linq/internal/GroupByExpr/funcs/GroupByExpr.exec.md)|Gets the next `Group`, or the end sentinel if there are no more groups\. On the first call, all of the items are loaded and grouped\.|
|[func group()](/doc/libraries/linq/internal/GroupByExpr/funcs/GroupByExpr.group.md)|Reads all of the items from the previous expression and distributes them into groups by key\.|
|`const end`|The sentinel value which marks the end of the query\.|
|`var groups`|The list of groups\. Null until the first execution\.|
|`var i`|The index of the next group to return\.|
|`const keySel`|A function that returns the key of an item\.|
|`const next`|The previous expression in the chain\.|


## Static Members:
_This class does not define public static members._
