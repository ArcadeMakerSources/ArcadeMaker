# LinkedList \(class\)
**Namespace:** `std`

Represents a collection of nodes where each node points to the next one\.


## Constructors:
|Signature|Summary|
|---------|---------|
|constructor()|Initializes a new empty linked list.|
|constructor(range)|Initializes a new linked list containing the values of the given collection. |



## Instance Members:
|Name|Summary|
|---------|---------|
|getNodes\(\)|Gets an iterable object that iterates over the nodes of the list, instead of over their values\.|
|getLastNode\(\)|Gets the last node of the list, or null if the list is empty\.|
|clear\(\)|Removes all of the elements from the list\.|
|count\(\)|Gets the number of elements in the list\.|
|getIterator\(\)|Gets an object that can iterate on the values of this list\.|
|get\(i\)|Gets the value at the given index\. |
|add\(val?\)|Adds a value to the end of the list\. |
|addRange\(range\)|Adds a collection of values to the end of the list\. |
|removeAt\(i\)|Removes the element at the given index\. Throws an `Exception` if the list is empty\. |
|set\(i, val?\)|Sets the value at the given index\.  |
|insert\(i, val?\)|Inserts a value at the given index\.  |
|insertRange\(i, range\)|Inserts a collection of values at the given index\. Throws an `Exception` if the index is out of range\.  |
|first|The first node of the list, or null if the list is empty\.|


## Static Members:
_This class does not define public static members._
