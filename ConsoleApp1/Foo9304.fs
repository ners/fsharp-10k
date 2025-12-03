namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9304 = Foo of Foo9303 | Bar

[<RequireQualifiedAccess>]
module Foo9304 =
    let foo: Foo9304 = Foo9304.Foo Foo9303.foo
