# Generics Assignment


## Q1: What is a generic class? Why use generics?

A generic class is a class that has a type parameter (like `T`). The real type is chosen when we create the object, not when we write the class.

```csharp
List<int> numbers = new List<int>();
List<string> names = new List<string>();
```

Why use generics:

- Type safety: errors are caught at compile time.
- Reusability: one class works with many types.
- Better performance: no boxing/unboxing for value types.
- Cleaner code: no need to write the same class again for each type.

---

## Q2: Generic class Container<T> with Add and Get

Solved in code: `Container<T>`.

---

## Q3: What are multiple type parameters? Write Pair<TKey, TValue>

A generic class can have more than one type parameter, separated by a comma. Each one can be a different type.

```csharp
public class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }
}
```

Used for key-value pairs, caching, and mapping relationships. Full code: `Pair<TKey, TValue>`.

---

## Q4: What is a generic method? Write Swap<T>

A generic method has its own type parameter after the method name. The method can be generic even if the class is not. The type is inferred from the arguments.

```csharp
public static void Swap<T>(ref T a, ref T b)
{
    T temp = a;
    a = b;
    b = temp;
}
```

---

## Q5: Generic method FindMax<T>

Solved in code: `MethodsHelper.FindMax<T>`. It uses the constraint `where T : IComparable<T>` so we can use `CompareTo`.

---

## Q6: What is a generic interface? Write IRepository<T>

An interface can be generic too. Any class that implements it must specify the type argument. The type parameter is used in the members of the interface.

```csharp
public interface IRepository<T>
{
    void Add(T item);
    T Get(int id);
    List<T> GetAll();
}
```

Full code with `ProductRepository`: Q6 in `Program.cs`.

---

## Q7: What is the 'struct' constraint?

`where T : struct` allows only value types (int, double, bool, DateTime, structs, Nullable<T>). Reference types like string or classes are not allowed.

```csharp
public class StructBox<T> where T : struct
{
    public T Value { get; set; }
}
```

`StructBox<int>` is OK. `StructBox<string>` gives a compile error.

---

## Q8: What is the 'class' constraint?

`where T : class` allows only reference types (classes, string, arrays, interfaces, delegates). Value types like int are not allowed.

```csharp
public class ClassBox<T> where T : class
{
    public T Item { get; set; }
}
```

`ClassBox<string>` is OK. `ClassBox<int>` gives a compile error.

---

## Q9: What is the 'new()' constraint?

`where T : new()` means T must have a public parameterless constructor. This lets us create an object using `new T()` inside the generic class.

```csharp
public class Factory<T> where T : new()
{
    public T Create()
    {
        return new T();
    }
}
```

`string` is not allowed because it has no public parameterless constructor.

---

## Q10: What is the interface constraint?

`where T : IMyInterface` means T must implement that interface. So we can safely call the interface methods on T.

```csharp
public class Printer<T> where T : IPrintable
{
    public void PrintItem(T item)
    {
        item.Print();
    }
}
```

---

## Q11: What is the base class constraint?

`where T : BaseClass` means T must be the base class itself or inherit from it. So we can use the base class members.

```csharp
public class PersonService<T> where T : Person
{
    public void ShowName(T person)
    {
        Console.WriteLine(person.Name);
    }
}
```

---

## Q12: How do you apply multiple constraints?

We write them after one `where`, separated by commas. The order matters:

1. Base class (if any)
2. Interface(s)
3. `new()` (if any) - it must be last

```csharp
public class EntityRepository<T> where T : BaseEntity, IAuditable, new()
{
}
```

---

## Q13: What does the 'default' keyword do in generics?

Inside a generic class we don't know if T is a value type or a reference type, so we can't write `null` or `0`. `default(T)` gives the default value of T:

- 0 for numbers
- false for bool
- null for reference types

```csharp
public static T GetDefault<T>()
{
    return default(T);
}
```

---

## Q14: SafeList<T> that returns default when the index is invalid

Solved in code: `SafeList<T>`.

---

## Q15: What is covariance? Explain the 'out' keyword

Covariance means we can use a more derived type than the one specified. If `Dog` inherits from `Animal`, then `IProducer<Dog>` can be assigned to `IProducer<Animal>`.

The `out` keyword marks the type parameter as output only. T can be used as a return type or a property getter, but not as a method parameter.

```csharp
public interface IProducer<out T>
{
    T Get();
}
```

---

## Q16: What is contravariance? Explain the 'in' keyword

Contravariance means we can use a less derived type than the one specified. If `Dog` inherits from `Animal`, then `IProcessor<Animal>` can be assigned to `IProcessor<Dog>`. A processor of animals can process dogs.

The `in` keyword marks the type parameter as input only. T can be used as a method parameter, but not as a return type.

```csharp
public interface IProcessor<in T>
{
    void Process(T item);
}
```

---

## Q17: What is the difference between covariance and contravariance?

| | Covariance | Contravariance |
|---|---|---|
| Keyword | `out` | `in` |
| T is used as | Output (return type) | Input (parameter) |
| Direction | Derived to Base | Base to Derived |
| Example | `IProducer<Dog>` to `IProducer<Animal>` | `IProcessor<Animal>` to `IProcessor<Dog>` |

---

## Q18: How do static members work in generic types?

Each closed generic type (each different type argument) has its own copy of the static members. So `Counter<int>.Count` and `Counter<string>.Count` are two different variables.

In the code (Q18), we create two `Counter<int>` objects and one `Counter<string>` object. The output is 2 for `Counter<int>` and 1 for `Counter<string>`.

---

## Q19: How can you inherit from a generic class?

There are two ways:

1. Close the type parameter with a specific type:

```csharp
public class IntList : BaseList<int> { }
```

2. Keep the class generic and pass the type parameter on:

```csharp
public class MyList<T> : BaseList<T> { }
```

---

## Q20: Cache<TKey, TValue> with Add, Get, Remove, Contains and expiration

Solved in code: `Cache<TKey, TValue>`.

- `Add` stores the value with an expiration time (`TimeSpan`).
- `Get` returns the value, or `default` if the key is missing or expired.
- `Remove` deletes the key.
- `Contains` checks the key and removes it if it is expired.
