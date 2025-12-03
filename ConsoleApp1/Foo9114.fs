namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9114 = Foo of Foo9113 | Bar

[<RequireQualifiedAccess>]
module Foo9114 =
    let foo: Foo9114 = Foo9114.Foo Foo9113.foo
