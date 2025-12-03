namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8711 = Foo of Foo8710 | Bar

[<RequireQualifiedAccess>]
module Foo8711 =
    let foo: Foo8711 = Foo8711.Foo Foo8710.foo
