namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9285 = Foo of Foo9284 | Bar

[<RequireQualifiedAccess>]
module Foo9285 =
    let foo: Foo9285 = Foo9285.Foo Foo9284.foo
