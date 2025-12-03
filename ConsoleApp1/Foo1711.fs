namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1711 = Foo of Foo1710 | Bar

[<RequireQualifiedAccess>]
module Foo1711 =
    let foo: Foo1711 = Foo1711.Foo Foo1710.foo
