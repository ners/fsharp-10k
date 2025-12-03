namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2279 = Foo of Foo2278 | Bar

[<RequireQualifiedAccess>]
module Foo2279 =
    let foo: Foo2279 = Foo2279.Foo Foo2278.foo
