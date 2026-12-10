# QueryIterator \(class\)
**Namespace:** `linq`

Iterates over the results of a query\.




## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(this.expr, this.end)|Initializes a new iterator of a query.  |



## Instance Members:
|Name|Summary|
|---------|---------|
|next\(\)|Moves to the next item\. Returns whether there is a current item\.|
|getValue\(\)|Gets the current item\.|
|current|The current item\.|
|end|The sentinel value returned by the expression when there are no more items\.|
|expr|The expression to execute to get the next item\.|


## Static Members:
_This class does not define public static members._
