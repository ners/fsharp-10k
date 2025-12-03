namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1662 = Foo of Foo1661 | Bar

[<RequireQualifiedAccess>]
module Foo1662 =
    let foo: Foo1662 = Foo1662.Foo Foo1661.foo
