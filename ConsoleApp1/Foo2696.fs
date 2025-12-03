namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2696 = Foo of Foo2695 | Bar

[<RequireQualifiedAccess>]
module Foo2696 =
    let foo: Foo2696 = Foo2696.Foo Foo2695.foo
