namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2247 = Foo of Foo2246 | Bar

[<RequireQualifiedAccess>]
module Foo2247 =
    let foo: Foo2247 = Foo2247.Foo Foo2246.foo
