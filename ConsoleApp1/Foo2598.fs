namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2598 = Foo of Foo2597 | Bar

[<RequireQualifiedAccess>]
module Foo2598 =
    let foo: Foo2598 = Foo2598.Foo Foo2597.foo
