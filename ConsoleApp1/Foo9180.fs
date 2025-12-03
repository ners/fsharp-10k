namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9180 = Foo of Foo9179 | Bar

[<RequireQualifiedAccess>]
module Foo9180 =
    let foo: Foo9180 = Foo9180.Foo Foo9179.foo
