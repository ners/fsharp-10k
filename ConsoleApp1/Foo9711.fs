namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9711 = Foo of Foo9710 | Bar

[<RequireQualifiedAccess>]
module Foo9711 =
    let foo: Foo9711 = Foo9711.Foo Foo9710.foo
