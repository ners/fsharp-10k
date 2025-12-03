namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9279 = Foo of Foo9278 | Bar

[<RequireQualifiedAccess>]
module Foo9279 =
    let foo: Foo9279 = Foo9279.Foo Foo9278.foo
