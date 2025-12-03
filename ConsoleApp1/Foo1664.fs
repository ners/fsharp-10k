namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1664 = Foo of Foo1663 | Bar

[<RequireQualifiedAccess>]
module Foo1664 =
    let foo: Foo1664 = Foo1664.Foo Foo1663.foo
