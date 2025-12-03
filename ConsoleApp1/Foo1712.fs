namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1712 = Foo of Foo1711 | Bar

[<RequireQualifiedAccess>]
module Foo1712 =
    let foo: Foo1712 = Foo1712.Foo Foo1711.foo
