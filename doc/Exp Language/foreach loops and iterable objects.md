# `foreach` loops
As any other loop type in Exp, `foreach` loops support the use of `counter` keyword, which lets you declare a special constant that holds the index of the current item in the collection:

`foreach x in items : counter i { println(i + ": " + x) }`

To make your own class iterable, mark it with the [std::Iterable](/doc/libraries/std/Iterable.md) attribute (`@Iterable class MyIterable (...) {...}`) and declare a `getIterator()` function.
This function should return an iterator object - writing an iterator class requires marking it with the [std::Iterator](/doc/libraries/std/Iterator.md) attribute and declaring the following functions:
```
next() {...} // should return false if the iteration is over; otherwise, true.
getValue() {...} // should return the current item.
```
When a `foreach` loop begins, the `getIterator()` function is called to obtain an iterator. Then, the iterator's `next()` function is called repeatedly. Each time it returns `true`, the `getValue()` function is called, and the value it returns is assigned to the current item in the collection. This process continues until `next()` returns `false`.

You can see some examples in the [std library source code](/src/Exp/libs/std.txt), in classes like `Array`, `Dictionary` or `LinkedList`.
