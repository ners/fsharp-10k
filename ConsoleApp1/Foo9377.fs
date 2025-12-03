namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9377 = Foo of Foo9376 | Bar

[<RequireQualifiedAccess>]
module Foo9377 =
    let foo: Foo9377 = Foo9377.Foo Foo9376.foo
