namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1671 = Foo of Foo1670 | Bar

[<RequireQualifiedAccess>]
module Foo1671 =
    let foo: Foo1671 = Foo1671.Foo Foo1670.foo
