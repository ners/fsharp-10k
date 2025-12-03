namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2341 = Foo of Foo2340 | Bar

[<RequireQualifiedAccess>]
module Foo2341 =
    let foo: Foo2341 = Foo2341.Foo Foo2340.foo
