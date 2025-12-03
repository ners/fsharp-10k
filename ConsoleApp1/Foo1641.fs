namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1641 = Foo of Foo1640 | Bar

[<RequireQualifiedAccess>]
module Foo1641 =
    let foo: Foo1641 = Foo1641.Foo Foo1640.foo
