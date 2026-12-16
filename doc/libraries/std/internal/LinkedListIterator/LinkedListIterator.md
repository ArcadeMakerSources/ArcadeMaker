# LinkedListIterator \(class\)
**Namespace:** `std`

Iterates over the values or the nodes of a `LinkedList`\.



## [Constructors](/doc/libraries/std/internal/LinkedListIterator/funcs/LinkedListIterator.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor(this.node)`|Initializes a new iterator that yields values, starting from the given node. |
|`constructor(this.node, this.iterateNodes)`|Initializes a new iterator starting from the given node.|



## Instance Members:
|Name|Summary|
|---------|---------|
|[func next()](/doc/libraries/std/internal/LinkedListIterator/funcs/LinkedListIterator.next.md)|Moves to the next node\. Returns whether there is a current node\.|
|[func getValue()](/doc/libraries/std/internal/LinkedListIterator/funcs/LinkedListIterator.getValue.md)|Gets the current node, or its value, depending on `iterateNodes`\.|
|`var iterateNodes`|Whether the iterator yields the nodes themselves \(true\) or their values \(false\)\.|
|`var node`|The current node\.|


## Static Members:
_This class does not define public static members._
