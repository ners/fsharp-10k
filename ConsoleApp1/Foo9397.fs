namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9397 = Foo of Foo9396 | Bar

[<RequireQualifiedAccess>]
module Foo9397 =
    let foo: Foo9397 = Foo9397.Foo Foo9396.foo
