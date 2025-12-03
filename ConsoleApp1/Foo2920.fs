namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2920 = Foo of Foo2919 | Bar

[<RequireQualifiedAccess>]
module Foo2920 =
    let foo: Foo2920 = Foo2920.Foo Foo2919.foo
