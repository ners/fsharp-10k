namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9006 = Foo of Foo9005 | Bar

[<RequireQualifiedAccess>]
module Foo9006 =
    let foo: Foo9006 = Foo9006.Foo Foo9005.foo
