# LinkedList \(class\)
**Namespace:** `std`

Represents a collection of nodes where each node points to the next one\.


## [Constructors](/doc/libraries/std/LinkedList/funcs/LinkedList.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor()`|Initializes a new empty linked list.|
|`constructor(range)`|Initializes a new linked list containing the values of the given collection. |



## Instance Members:
|Name|Summary|
|---------|---------|
|[func getNodes()](/doc/libraries/std/LinkedList/funcs/LinkedList.getNodes.md)|Gets an iterable object that iterates over the nodes of the list, instead of over their values\.|
|[func getLastNode()](/doc/libraries/std/LinkedList/funcs/LinkedList.getLastNode.md)|Gets the last node of the list, or null if the list is empty\.|
|[func clear()](/doc/libraries/std/LinkedList/funcs/LinkedList.clear.md)|Removes all of the elements from the list\.|
|[func count()](/doc/libraries/std/LinkedList/funcs/LinkedList.count.md)|Gets the number of elements in the list\.|
|[func getIterator()](/doc/libraries/std/LinkedList/funcs/LinkedList.getIterator.md)|Gets an object that can iterate on the values of this list\.|
|[func get(i)](/doc/libraries/std/LinkedList/funcs/LinkedList.get.md)|Gets the value at the given index\. |
|[func add(val?)](/doc/libraries/std/LinkedList/funcs/LinkedList.add.md)|Adds a value to the end of the list\. |
|[func addRange(range)](/doc/libraries/std/LinkedList/funcs/LinkedList.addRange.md)|Adds a collection of values to the end of the list\. |
|[func removeAt(i)](/doc/libraries/std/LinkedList/funcs/LinkedList.removeAt.md)|Removes the element at the given index\. Throws an `Exception` if the list is empty\. |
|[func set(i, val?)](/doc/libraries/std/LinkedList/funcs/LinkedList.set.md)|Sets the value at the given index\.  |
|[func insert(i, val?)](/doc/libraries/std/LinkedList/funcs/LinkedList.insert.md)|Inserts a value at the given index\.  |
|[func insertRange(i, range)](/doc/libraries/std/LinkedList/funcs/LinkedList.insertRange.md)|Inserts a collection of values at the given index\. Throws an `Exception` if the index is out of range\.  |
|`var first`|The first node of the list, or null if the list is empty\.|


## Static Members:
_This class does not define public static members._
