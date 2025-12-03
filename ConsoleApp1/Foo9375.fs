namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9375 = Foo of Foo9374 | Bar

[<RequireQualifiedAccess>]
module Foo9375 =
    let foo: Foo9375 = Foo9375.Foo Foo9374.foo
