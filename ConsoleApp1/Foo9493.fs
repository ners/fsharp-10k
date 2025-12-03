namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9493 = Foo of Foo9492 | Bar

[<RequireQualifiedAccess>]
module Foo9493 =
    let foo: Foo9493 = Foo9493.Foo Foo9492.foo
