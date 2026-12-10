# Dictionary \(class\)
**Namespace:** `std`

Represents a collection of keys and their associated values\.



## Constructors:
|Signature|Summary|
|---------|---------|
|constructor()|Initializes a new empty dictionary.|



## Instance Members:
|Name|Summary|
|---------|---------|
|getIterator\(\)|Gets an object that can iterate on the key\-value pairs of this dictionary\.|
|clear\(\)|Removes all of the keys and values from the dictionary\.|
|toString\(\)|Returns a string representation of the dictionary, in the format `[key: value, key: value]`\.|
|get\(key\)|Gets the value associated with the given key\. Throws an `Exception` if the key was not found\. |
|containsKey\(key\)|Returns whether the dictionary contains the given key\. |
|remove\(key\)|Removes the given key and its value\. Returns whether the key was found and removed\. |
|set\(key, val?\)|Sets the value associated with the given key\. Adds the key if it does not exist yet\.  |


## Static Members:
_This class does not define public static members._
