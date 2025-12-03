namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2494 = Foo of Foo2493 | Bar

[<RequireQualifiedAccess>]
module Foo2494 =
    let foo: Foo2494 = Foo2494.Foo Foo2493.foo
