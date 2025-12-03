namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9494 = Foo of Foo9493 | Bar

[<RequireQualifiedAccess>]
module Foo9494 =
    let foo: Foo9494 = Foo9494.Foo Foo9493.foo
