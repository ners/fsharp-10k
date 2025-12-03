namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1663 = Foo of Foo1662 | Bar

[<RequireQualifiedAccess>]
module Foo1663 =
    let foo: Foo1663 = Foo1663.Foo Foo1662.foo
