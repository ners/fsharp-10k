namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9918 = Foo of Foo9917 | Bar

[<RequireQualifiedAccess>]
module Foo9918 =
    let foo: Foo9918 = Foo9918.Foo Foo9917.foo
