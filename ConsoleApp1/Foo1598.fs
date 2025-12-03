namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1598 = Foo of Foo1597 | Bar

[<RequireQualifiedAccess>]
module Foo1598 =
    let foo: Foo1598 = Foo1598.Foo Foo1597.foo
