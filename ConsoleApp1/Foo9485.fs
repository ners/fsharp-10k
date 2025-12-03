namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9485 = Foo of Foo9484 | Bar

[<RequireQualifiedAccess>]
module Foo9485 =
    let foo: Foo9485 = Foo9485.Foo Foo9484.foo
