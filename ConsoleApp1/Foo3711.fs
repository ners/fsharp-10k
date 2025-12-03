namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3711 = Foo of Foo3710 | Bar

[<RequireQualifiedAccess>]
module Foo3711 =
    let foo: Foo3711 = Foo3711.Foo Foo3710.foo
