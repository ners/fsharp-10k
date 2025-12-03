namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9354 = Foo of Foo9353 | Bar

[<RequireQualifiedAccess>]
module Foo9354 =
    let foo: Foo9354 = Foo9354.Foo Foo9353.foo
