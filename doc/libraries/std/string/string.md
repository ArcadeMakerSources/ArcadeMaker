# string \(class\)
**Namespace:** `std`

Represents text as a read\-only sequence of UTF\-16 units\.


## Constructors:
|Signature|Summary|
|---------|---------|
|`constructor(carr)`|initializes a new string from the given char array. |
|`constructor()`|Initializes a new empty string.|



## Instance Members:
|Name|Summary|
|---------|---------|
|`func getIterator()`|Gets an object that can iterate on the chars of this string\.|
|`func length()`|Gets the number of chars in the string\.|
|`func toCharArr()`|Returns a copy of the chars of this string as an array\.|
|`func toNum()`|Parses the string as a number\. Supports an optional leading sign and a single decimal point\. Throws an `Exception` if the string contains invalid characters or multiple decimal points\.|
|`func equals(obj?)`|Returns whether the given value is a string which its text equals the text of this instance\. |
|`func equalsIgnoreCase(obj?)`|Returns whether the given value is a string which its text equals the text of this instance, ignoring case\. |
|`func charAt(index)`|Gets the char at the given index\. |
|`func split(c)`|Splits the string into an array of substrings, separated by the given char\. |
|`func substr(stind, len)`|Returns a substring of this string\.  |
|`func remove(start, count)`|Returns a new string with the given range of chars removed\. This string is not modified\.  |
|`func replace(fromm, too)`|Returns a new string in which the occurrences of the given text are replaced with another text\. This string is not modified\.  |


## Static Members:
|Name|Summary|
|---------|---------|
|`func nullOrEmpty(str?)`|Returns whether the given string is null or has no chars\. |
|`func nullOrWhiteSpace(str?)`|Returns whether the given string is null or contains only white space chars \(space, new line and tab\)\. |
|`func join(strings) (+1 overloads)`|Concatenates the given strings into one string\. |
|`const empty`|An empty string\.|
