namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1685 = Foo of Foo1684 | Bar

[<RequireQualifiedAccess>]
module Foo1685 =
    let foo: Foo1685 = Foo1685.Foo Foo1684.foo
