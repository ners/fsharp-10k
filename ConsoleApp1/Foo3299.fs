namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3299 = Foo of Foo3298 | Bar

[<RequireQualifiedAccess>]
module Foo3299 =
    let foo: Foo3299 = Foo3299.Foo Foo3298.foo
