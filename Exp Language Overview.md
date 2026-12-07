# Exp Language: Overview
The language used by this engine for scripting is a custom language whose prototype is called Exp. It is interpreted by C#, using the .NET GC as its garbage collector.  
The language is inspired by many others, including JS, C++, and of course C#.  
It is dynamically typed, even though I’m usually against this kind of programming. However, I decided to make it this way because I wanted the language to be beginner‑friendly, and I have to admit that dynamic typing removes a lot of complexity.

Not because writing the variable type is complex or less readable - I don’t think it is - but because with a dynamically typed architecture you don’t need interfaces, generics, or many other similar constructs.

## Local variables
In Exp, you declare a local variable using the `var` or `const` keywords:
```
var x = 0
x = 1 // valid
const y = 0
y = 1 // error
```

## Functions
A function is declared using the `func` keyword:
```
func multiply(a, b)
{
    return a * b
}
```
By default, parameters are expected to receive a non-null argument. If you pass `null` as one of the arguments to the function above, a runtime exception will be thrown, stating that the parameter does not accept null.

To declare a nullable parameter, add a `?` suffix to the parameter name:
```
func createUser(name, password, passwordHint?)
{
   // "name" and "password" are guaranteed to be non-null, but "passwordHint" may be null
   ...
}
```

If your function body contains only a single short return statement, you can use the => operator followed by the expression instead of `{ return ... }`:
`func add(a, b) => a + b`

## Classes
Unlike many other dynamically typed languages, in Exp all class properties must be declared along with the class, and you cannot add new properties to an existing object instance at runtime.

Here’s a simple class declaration:
```
class Product (/*properties:*/ name, salary)
{
    constructor (name, salary)
    {
        // initialize the properties
        this.name = name // I have to use "this." because the "name" parameter hides the "name" property
        this.salary = salary
    }

    func print()
    {
        println(name + " (" + salary + "$)")
    }
}
```

Classes can also contain static members, which are associated with the class itself (not with a specific instance) and do not require an instance reference:
```
class Point (x, y)
{
    static const zero = new Point(0, 0) // static properties are declared inside the class body
    ...
    static func fromCurrLocation()
    {
       return new Point(GPS.getCurrLat(), GPS.getCurrLong())
    }
}

// using static members:
var pnt = Point.zero
const loc = Point.fromCurrLocation()
```

## Auto Constrcutors and "this." Parameters
To make your life easier, use auto constructors to init all the instance properties:
```
class User (name, password, age)
{
    constructor(...)
    {
        if password.length() < 8
        {
            throw new Exception("Password length must be 8 or higher")
        }
     }
}
```
equals to:
```
class User (name, password, age)
{
    constructor(name, password, age)
    {
        this.name = name
        this.password = password
        this.age = age
        
        if password.length() < 8
        {
            throw new Exception("Password length must be 8 or higher")
        }
    }
}
```
By default, the parameters of auto constructors are not nullable. Use the `std::NullableArg` attribute to mark a property as nullable in auto constructors, like `class Node (value, @std::NullableArg next) {...}`.
If you don't need to have any validation or logic in the constructor, you can just leave it without a body, but with a ; symbol:
`constructor(...);`
If you need a constructor that only initializes some of the properties, or that you need a constructor that initializes all of them but gets extra parameters other than just the properties, you can add the "this." prefix to the parameter names to define them as specific properties initializers:
```
class User (name, password, age)
{
    constructor(this.name, this.password, birthdate)
    {
        // this.name and this.password are now holding the values that were passed by the first 2 arguments
        age = Date.now().year - birthdate.year
    }
}
```

## Code organization
Exp uses namespaces for code organization. You define the namespace of a document using the namespace keyword at the beginning:
```
namespace game:
// all classes / functions / attributes declared in this document belong to the "game" namespace
```

To access a definition from another namespace, you can use the `::` symbol to separate the namespace from the definition, or mark the entire document as using that namespace:
```
// option 1:
namespace game:
println(math::sqrt(16))

// option 2:
using math
namespace game:
println(sqrt(16))
```

In ArcadeMaker, every script document added to an object event automatically uses the Exp standard namespace (`std`), the ArcadeMaker engine namespace (`ArcadeMaker`), and a `game` namespace for the game code by default, so you don’t need to write using directives for them each time.

## Querying collections

Use `q(collection)` from `std` to build a query over an iterable. Chain query operators, then call a terminal operation such as `toArr()` or `single()` to read the result.

```
using std

const topTwo = q([4, 4, 2, 3]).distinct().take(2).toArr() // [4, 2]
const same = q(topTwo).sequenceEquals([4, 2]) // true
const total = q(topTwo).aggregate(0, func(sum, item) => sum + item) // 6
```

| Operator | Behavior |
| --- | --- |
| `take(count)` | Yields up to `count` values from the start of the sequence. Zero and negative counts yield no values. |
| `distinct()` | Yields the first occurrence of each value. |
| `union(other)` | Yields each distinct value, visiting the current sequence before `other`. |
| `join(other, outerKey, innerKey, resultSelector)` | Yields `resultSelector(outerItem, innerItem)` for each pair with matching non-null keys. It preserves the order of the outer items and their inner matches. |
| `sequenceEquals(other)` | Returns whether both sequences contain equal values in the same order. |
| `aggregate(seed, accumulator)` | Folds values into `seed` using `accumulator(current, item)`. Empty sequences return the seed. |
| `aggregate(accumulator)` | Uses the first value as the seed. An empty sequence raises `INVALID_OPERATION`. |
| `single()` | Returns the sole value. Any other number of values raises `INVALID_OPERATION`. |
