# string \(class\)
**Namespace:** `std`

Represents text as a read\-only sequence of UTF\-16 code units\.


## [Constructors](/doc/libraries/std/string/funcs/string.constructor.md):
|Signature|Summary|
|---------|---------|
|`constructor()`|Initializes a new empty string.|
|`constructor(carr)`|initializes a new string from the given char array. |



## Instance Members:
|Name|Summary|
|---------|---------|
|[func getIterator()](/doc/libraries/std/string/funcs/string.getIterator.md)|Gets an object that can iterate on the chars of this string\.|
|[func length()](/doc/libraries/std/string/funcs/string.length.md)|Gets the number of chars in the string\.|
|[func toCharArr()](/doc/libraries/std/string/funcs/string.toCharArr.md)|Returns a copy of the chars of this string as an array\.|
|[func toNum()](/doc/libraries/std/string/funcs/string.toNum.md)|Parses the string as a number\. Supports an optional leading sign and a single decimal point\. Throws an `Exception` if the string contains invalid characters or multiple decimal points\.|
|[func equals(obj?)](/doc/libraries/std/string/funcs/string.equals.md)|Returns whether the given value is a string which its text equals the text of this instance\. |
|[func equalsIgnoreCase(obj?)](/doc/libraries/std/string/funcs/string.equalsIgnoreCase.md)|Returns whether the given value is a string which its text equals the text of this instance, ignoring case\. |
|[func charAt(index)](/doc/libraries/std/string/funcs/string.charAt.md)|Gets the char at the given index\. |
|[func split(c)](/doc/libraries/std/string/funcs/string.split.md)|Splits the string into an array of substrings, separated by the given char\. |
|[func substr(stind, len)](/doc/libraries/std/string/funcs/string.substr.md)|Returns a substring of this string\.  |
|[func remove(start, count)](/doc/libraries/std/string/funcs/string.remove.md)|Returns a new string with the given range of chars removed\. This string is not modified\.  |
|[func replace(fromm, too)](/doc/libraries/std/string/funcs/string.replace.md)|Returns a new string in which the occurrences of the given text are replaced with another text\. This string is not modified\.  |


## Static Members:
|Name|Summary|
|---------|---------|
|[func nullOrEmpty(str?)](/doc/libraries/std/string/funcs/string.nullOrEmpty.md)|Returns whether the given string is null or has no chars\. |
|[func nullOrWhiteSpace(str?)](/doc/libraries/std/string/funcs/string.nullOrWhiteSpace.md)|Returns whether the given string is null or contains only white space chars \(space, new line and tab\)\. |
|[func join(strings) (+1 overloads)](/doc/libraries/std/string/funcs/string.join.md)|Concatenates the given strings into one string\. |
|`const empty`|An empty string\.|
