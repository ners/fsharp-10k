namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9520 = Foo of Foo9519 | Bar

[<RequireQualifiedAccess>]
module Foo9520 =
    let foo: Foo9520 = Foo9520.Foo Foo9519.foo
