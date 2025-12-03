namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2520 = Foo of Foo2519 | Bar

[<RequireQualifiedAccess>]
module Foo2520 =
    let foo: Foo2520 = Foo2520.Foo Foo2519.foo
