namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2136 = Foo of Foo2135 | Bar

[<RequireQualifiedAccess>]
module Foo2136 =
    let foo: Foo2136 = Foo2136.Foo Foo2135.foo
