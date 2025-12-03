namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9626 = Foo of Foo9625 | Bar

[<RequireQualifiedAccess>]
module Foo9626 =
    let foo: Foo9626 = Foo9626.Foo Foo9625.foo
