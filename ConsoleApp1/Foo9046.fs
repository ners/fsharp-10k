namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9046 = Foo of Foo9045 | Bar

[<RequireQualifiedAccess>]
module Foo9046 =
    let foo: Foo9046 = Foo9046.Foo Foo9045.foo
