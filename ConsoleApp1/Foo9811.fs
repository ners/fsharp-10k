namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9811 = Foo of Foo9810 | Bar

[<RequireQualifiedAccess>]
module Foo9811 =
    let foo: Foo9811 = Foo9811.Foo Foo9810.foo
