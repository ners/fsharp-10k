namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1561 = Foo of Foo1560 | Bar

[<RequireQualifiedAccess>]
module Foo1561 =
    let foo: Foo1561 = Foo1561.Foo Foo1560.foo
