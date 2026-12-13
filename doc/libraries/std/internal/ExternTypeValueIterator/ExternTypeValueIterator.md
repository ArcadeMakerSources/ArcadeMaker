# ExternTypeValueIterator \(class\)
**Namespace:** `std`

Iterates over an instance of a \.NET type which implements `System.Collections.IEnumerable`\.



## [Constructors](/doc/libraries/std/internal/ExternTypeValueIterator/funcs/ExternTypeValueIterator.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.value)`|Initializes a new iterator for the given .NET value. Throws an `Exception` if the value does not implement `System.Collections.IEnumerable`.|



## Instance Members:
|Name|Summary|
|---------|---------|
|[func next()](/doc/libraries/std/internal/ExternTypeValueIterator/funcs/ExternTypeValueIterator.next.md)|Moves to the next element\. Returns whether there is a current element\.|
|[func getValue()](/doc/libraries/std/internal/ExternTypeValueIterator/funcs/ExternTypeValueIterator.getValue.md)|Gets the current element\.|
|`const it`|The \.NET enumerator used for the iteration\.|
|`const value`|The \.NET value to iterate over\.|


## Static Members:
_This class does not define public static members._
