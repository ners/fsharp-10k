namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1707 = Foo of Foo1706 | Bar

[<RequireQualifiedAccess>]
module Foo1707 =
    let foo: Foo1707 = Foo1707.Foo Foo1706.foo
