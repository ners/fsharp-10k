namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1695 = Foo of Foo1694 | Bar

[<RequireQualifiedAccess>]
module Foo1695 =
    let foo: Foo1695 = Foo1695.Foo Foo1694.foo
