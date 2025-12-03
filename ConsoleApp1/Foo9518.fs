namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9518 = Foo of Foo9517 | Bar

[<RequireQualifiedAccess>]
module Foo9518 =
    let foo: Foo9518 = Foo9518.Foo Foo9517.foo
