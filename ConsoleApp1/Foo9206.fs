namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9206 = Foo of Foo9205 | Bar

[<RequireQualifiedAccess>]
module Foo9206 =
    let foo: Foo9206 = Foo9206.Foo Foo9205.foo
