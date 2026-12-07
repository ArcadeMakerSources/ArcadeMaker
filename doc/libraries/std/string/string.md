# string \(class\)
**Namespace:** `std`

Represents text as a read\-only sequence of UTF\-16 units\.


## Instance Members:
|Name|Summary|
|------|------|
|string\.ctor\(\) \(\+1 overloads\)|Initializes a new empty string\.|
|getIterator\(\)|Gets an object that can iterate on the chars of this string\.|
|length\(\)|Gets the number of chars in the string\.|
|toCharArr\(\)|Returns a copy of the chars of this string as an array\.|
|toNum\(\)|Parses the string as a number\. Supports an optional leading sign and a single decimal point\.
Throws an \`Exception\` if the string contains invalid characters or multiple decimal points\.|
|equals\(obj?\)||
|equalsIgnoreCase\(obj?\)|Returns whether the given value is a string which its text equals the text of this instance, ignoring case\.
|
|charAt\(index\)|Gets the char at the given index\.
|
|split\(c\)|Splits the string into an array of substrings, separated by the given char\.
|
|substr\(stind, len\)|Returns a substring of this string\.

|
|remove\(start, count\)||
|replace\(fromm, too\)||
|chars||


## Static Members:
|Name|Summary|
|------|------|
|nullOrEmpty\(str?\)||
|nullOrWhiteSpace\(str?\)||
|join\(strings\) \(\+1 overloads\)||
|empty||
