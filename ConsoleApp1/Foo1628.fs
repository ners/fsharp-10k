namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1628 = Foo of Foo1627 | Bar

[<RequireQualifiedAccess>]
module Foo1628 =
    let foo: Foo1628 = Foo1628.Foo Foo1627.foo
