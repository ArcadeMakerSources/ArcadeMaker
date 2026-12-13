# QueryIterator \(class\)
**Namespace:** `linq`

Iterates over the results of a query\.




## [Constructors](/doc/libraries/linq/internal/QueryIterator/funcs/QueryIterator.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.expr, this.end)`|Initializes a new iterator of a query.  |



## Instance Members:
|Name|Summary|
|---------|---------|
|[func next()](/doc/libraries/linq/internal/QueryIterator/funcs/QueryIterator.next.md)|Moves to the next item\. Returns whether there is a current item\.|
|[func getValue()](/doc/libraries/linq/internal/QueryIterator/funcs/QueryIterator.getValue.md)|Gets the current item\.|
|`var current`|The current item\.|
|`const end`|The sentinel value returned by the expression when there are no more items\.|
|`const expr`|The expression to execute to get the next item\.|


## Static Members:
_This class does not define public static members._
