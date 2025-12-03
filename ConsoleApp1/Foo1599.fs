namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1599 = Foo of Foo1598 | Bar

[<RequireQualifiedAccess>]
module Foo1599 =
    let foo: Foo1599 = Foo1599.Foo Foo1598.foo
