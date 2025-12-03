namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1626 = Foo of Foo1625 | Bar

[<RequireQualifiedAccess>]
module Foo1626 =
    let foo: Foo1626 = Foo1626.Foo Foo1625.foo
