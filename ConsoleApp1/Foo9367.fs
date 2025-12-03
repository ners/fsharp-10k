namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9367 = Foo of Foo9366 | Bar

[<RequireQualifiedAccess>]
module Foo9367 =
    let foo: Foo9367 = Foo9367.Foo Foo9366.foo
