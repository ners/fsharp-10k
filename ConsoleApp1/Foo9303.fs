namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9303 = Foo of Foo9302 | Bar

[<RequireQualifiedAccess>]
module Foo9303 =
    let foo: Foo9303 = Foo9303.Foo Foo9302.foo
