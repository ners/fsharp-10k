namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4711 = Foo of Foo4710 | Bar

[<RequireQualifiedAccess>]
module Foo4711 =
    let foo: Foo4711 = Foo4711.Foo Foo4710.foo
