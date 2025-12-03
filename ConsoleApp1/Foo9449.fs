namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9449 = Foo of Foo9448 | Bar

[<RequireQualifiedAccess>]
module Foo9449 =
    let foo: Foo9449 = Foo9449.Foo Foo9448.foo
