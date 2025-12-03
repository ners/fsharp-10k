namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1699 = Foo of Foo1698 | Bar

[<RequireQualifiedAccess>]
module Foo1699 =
    let foo: Foo1699 = Foo1699.Foo Foo1698.foo
