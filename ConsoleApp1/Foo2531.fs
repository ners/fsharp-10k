namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2531 = Foo of Foo2530 | Bar

[<RequireQualifiedAccess>]
module Foo2531 =
    let foo: Foo2531 = Foo2531.Foo Foo2530.foo
