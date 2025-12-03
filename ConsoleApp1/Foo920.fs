namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo920 = Foo of Foo919 | Bar

[<RequireQualifiedAccess>]
module Foo920 =
    let foo: Foo920 = Foo920.Foo Foo919.foo
