namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1562 = Foo of Foo1561 | Bar

[<RequireQualifiedAccess>]
module Foo1562 =
    let foo: Foo1562 = Foo1562.Foo Foo1561.foo
