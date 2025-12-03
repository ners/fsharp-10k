namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9122 = Foo of Foo9121 | Bar

[<RequireQualifiedAccess>]
module Foo9122 =
    let foo: Foo9122 = Foo9122.Foo Foo9121.foo
