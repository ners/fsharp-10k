namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9812 = Foo of Foo9811 | Bar

[<RequireQualifiedAccess>]
module Foo9812 =
    let foo: Foo9812 = Foo9812.Foo Foo9811.foo
