namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1661 = Foo of Foo1660 | Bar

[<RequireQualifiedAccess>]
module Foo1661 =
    let foo: Foo1661 = Foo1661.Foo Foo1660.foo
