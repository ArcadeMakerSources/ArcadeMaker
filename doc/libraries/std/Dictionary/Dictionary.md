# Dictionary \(class\)
**Namespace:** `std`

Represents a collection of keys and their associated values\.



## Constructors:
|Signature|Summary|
|---------|---------|
|`constructor()`|Initializes a new empty dictionary.|



## Instance Members:
|Name|Summary|
|---------|---------|
|`func getIterator()`|Gets an object that can iterate on the key\-value pairs of this dictionary\.|
|`func clear()`|Removes all of the keys and values from the dictionary\.|
|`func toString()`|Returns a string representation of the dictionary, in the format `[key: value, key: value]`\.|
|`func get(key)`|Gets the value associated with the given key\. Throws an `Exception` if the key was not found\. |
|`func containsKey(key)`|Returns whether the dictionary contains the given key\. |
|`func remove(key)`|Removes the given key and its value\. Returns whether the key was found and removed\. |
|`func set(key, val?)`|Sets the value associated with the given key\. Adds the key if it does not exist yet\.  |


## Static Members:
_This class does not define public static members._
