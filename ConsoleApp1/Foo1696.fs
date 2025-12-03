namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1696 = Foo of Foo1695 | Bar

[<RequireQualifiedAccess>]
module Foo1696 =
    let foo: Foo1696 = Foo1696.Foo Foo1695.foo
