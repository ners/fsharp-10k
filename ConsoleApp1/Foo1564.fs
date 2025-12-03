namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1564 = Foo of Foo1563 | Bar

[<RequireQualifiedAccess>]
module Foo1564 =
    let foo: Foo1564 = Foo1564.Foo Foo1563.foo
