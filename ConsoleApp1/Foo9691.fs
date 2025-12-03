namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9691 = Foo of Foo9690 | Bar

[<RequireQualifiedAccess>]
module Foo9691 =
    let foo: Foo9691 = Foo9691.Foo Foo9690.foo
