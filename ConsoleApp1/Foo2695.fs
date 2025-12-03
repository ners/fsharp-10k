namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2695 = Foo of Foo2694 | Bar

[<RequireQualifiedAccess>]
module Foo2695 =
    let foo: Foo2695 = Foo2695.Foo Foo2694.foo
