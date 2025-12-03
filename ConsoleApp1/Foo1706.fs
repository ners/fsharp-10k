namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1706 = Foo of Foo1705 | Bar

[<RequireQualifiedAccess>]
module Foo1706 =
    let foo: Foo1706 = Foo1706.Foo Foo1705.foo
