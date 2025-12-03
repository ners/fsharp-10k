namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9396 = Foo of Foo9395 | Bar

[<RequireQualifiedAccess>]
module Foo9396 =
    let foo: Foo9396 = Foo9396.Foo Foo9395.foo
