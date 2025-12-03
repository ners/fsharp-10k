namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2706 = Foo of Foo2705 | Bar

[<RequireQualifiedAccess>]
module Foo2706 =
    let foo: Foo2706 = Foo2706.Foo Foo2705.foo
