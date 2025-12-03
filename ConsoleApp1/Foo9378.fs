namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9378 = Foo of Foo9377 | Bar

[<RequireQualifiedAccess>]
module Foo9378 =
    let foo: Foo9378 = Foo9378.Foo Foo9377.foo
