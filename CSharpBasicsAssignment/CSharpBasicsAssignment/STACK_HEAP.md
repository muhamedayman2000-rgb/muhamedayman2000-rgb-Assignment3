# Stack and Heap

`0x100` is an example address.

## Line 1: `Order o1 = new Order { OrderId = 1, CustomerName = "Ali" };`

```
STACK                    HEAP
+--------------+         0x100: Order object
| o1 = 0x100   |-------> +------------------------+
+--------------+         | OrderId         = 1    |
                         | CustomerName    = "Ali"|
                         | Quantity        = 0    |
                         | UnitPrice       = 0    |
                         | TotalPrice      = 0    |
                         | IsPaid          = false|
                         | DiscountPercent = 0    |
                         | ShippingCity    = ""   |
                         | Priority        = '\0' |
                         | ItemCode        = 0    |
                         +------------------------+
```

A new object was created on the heap, and `o1` holds its address.
(Strings are reference types too; they are written inside the box to keep it simple.)

## Line 2: `Order o2 = o1;`

```
STACK                    HEAP
+--------------+         0x100: Order object
| o1 = 0x100   |----+--> +------------------------+
+--------------+    |    | OrderId         = 1    |
| o2 = 0x100   |----+    | CustomerName    = "Ali"|
+--------------+         | IsPaid          = false|
                         | (other fields same)    |
                         +------------------------+
```

Only the address was copied; no new object was created.

## Line 3: `o2.IsPaid = true;`

```
STACK                    HEAP
+--------------+         0x100: Order object
| o1 = 0x100   |----+--> +------------------------+
+--------------+    |    | OrderId         = 1    |
| o2 = 0x100   |----+    | CustomerName    = "Ali"|
+--------------+         | IsPaid          = true |
                         | (other fields same)    |
                         +------------------------+
```

The object's `IsPaid` changed, so both `o1` and `o2` see `true`.

## What would be different with structs?

A struct variable holds the data itself, not an address. With `Point p2 = p1;`
there would be two separate copies on the stack, so changing `p2.X` does not
change `p1.X`. If `Order` were a struct, `o2.IsPaid = true` would change `o2` only.

```
STACK
+---------------------+
| p1: X = 1,  Y = 2   |
+---------------------+
| p2: X = 99, Y = 2   |
+---------------------+
```
