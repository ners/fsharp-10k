namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9179 = Foo of Foo9178 | Bar

[<RequireQualifiedAccess>]
module Foo9179 =
    let foo: Foo9179 = Foo9179.Foo Foo9178.foo
