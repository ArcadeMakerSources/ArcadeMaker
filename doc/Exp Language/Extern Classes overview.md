# Extern Classes

Extern classes provide an interface for interacting with C# APIs from within Exp code, without writing any C# bridges for that.
The interpreter uses the .NET reflection APIs to do so, so you should NOT use it in performance critical cases. Invoking a function of an extern class in Step event of a game, for example, is a very bad idea.

To define an extern class, use:

```
extern class ClassName = "C#FullTypeName"
```

Example:

```
extern class File = "System.IO.File"
extern class IntList = "System.Collections.Generic.SortedSet<int>"
extern class ErrorsStack = "System.Collections.Generic.Stack<System.Exception>"
```

---

## Using Extern Classes

Once an extern class is defined, you can:

- Invoke its static methods or get/set its static properties.
- Use the new keyword to create an instance and access its non‑static members.

Extern classes should ideally feel exactly like normal classes. The `ToString()` methods are used when converting extern instances to strings, and you can test whether an extern instance extends or implements another extern class, using the `is` operator, or iterate over it in `foreach` loops, if it implements `IEnumerable`.

If an extern method returns an instance of a class you did not explicitly define as extern, you can still use that instance normally.

---

Example: Using `System.Text.StringBuilder`

```
extern class StringBuilder = "System.Text.StringBuilder"

func makeGreeting(name) {
    const sb = new StringBuilder()
    sb.append("Hello, ")
    sb.append(name)
    sb.append('!')
    return sb.toString()
}

const message = makeGreeting("Ben")
println(message) // prints: Hello, Ben!
```

Notes:

- Exp automatically lowercases method/property names.
- Strings and numbers are converted to their C# equivalents.

---

Example: Using `System.IO.File`

```
extern class File = "System.IO.File"

func readConfig() {
    const content = File.readAllText("config.txt")
    return content
}

func writeLog(message) {
    File.appendAllText("app.log", message + "\n")
}

const config = readConfig()
println(config)

writeLog("Application started")
```

---
