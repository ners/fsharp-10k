namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9502 = Foo of Foo9501 | Bar

[<RequireQualifiedAccess>]
module Foo9502 =
    let foo: Foo9502 = Foo9502.Foo Foo9501.foo
