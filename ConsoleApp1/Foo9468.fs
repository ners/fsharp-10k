namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9468 = Foo of Foo9467 | Bar

[<RequireQualifiedAccess>]
module Foo9468 =
    let foo: Foo9468 = Foo9468.Foo Foo9467.foo
