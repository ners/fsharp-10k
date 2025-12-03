namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1563 = Foo of Foo1562 | Bar

[<RequireQualifiedAccess>]
module Foo1563 =
    let foo: Foo1563 = Foo1563.Foo Foo1562.foo
