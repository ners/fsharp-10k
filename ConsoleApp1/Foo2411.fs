namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2411 = Foo of Foo2410 | Bar

[<RequireQualifiedAccess>]
module Foo2411 =
    let foo: Foo2411 = Foo2411.Foo Foo2410.foo
