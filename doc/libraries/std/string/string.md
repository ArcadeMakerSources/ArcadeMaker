# string \(class\)
**Namespace:** `std`

Represents text as a read\-only sequence of UTF\-16 units\.


## Constructors:
|Signature|Summary|
|---------|---------|
|constructor(carr)|initializes a new string from the given char array. |
|constructor()|Initializes a new empty string.|



## Instance Members:
|Name|Summary|
|---------|---------|
|getIterator\(\)|Gets an object that can iterate on the chars of this string\.|
|length\(\)|Gets the number of chars in the string\.|
|toCharArr\(\)|Returns a copy of the chars of this string as an array\.|
|toNum\(\)|Parses the string as a number\. Supports an optional leading sign and a single decimal point\. Throws an `Exception` if the string contains invalid characters or multiple decimal points\.|
|equals\(obj?\)|Returns whether the given value is a string which its text equals the text of this instance\. |
|equalsIgnoreCase\(obj?\)|Returns whether the given value is a string which its text equals the text of this instance, ignoring case\. |
|charAt\(index\)|Gets the char at the given index\. |
|split\(c\)|Splits the string into an array of substrings, separated by the given char\. |
|substr\(stind, len\)|Returns a substring of this string\.  |
|remove\(start, count\)|Returns a new string with the given range of chars removed\. This string is not modified\.  |
|replace\(fromm, too\)|Returns a new string in which the occurrences of the given text are replaced with another text\. This string is not modified\.  |


## Static Members:
|Name|Summary|
|---------|---------|
|nullOrEmpty\(str?\)|Returns whether the given string is null or has no chars\. |
|nullOrWhiteSpace\(str?\)|Returns whether the given string is null or contains only white space chars \(space, new line and tab\)\. |
|join\(strings\) \(\+1 overloads\)|Concatenates the given strings into one string\. |
|empty|An empty string\.|
