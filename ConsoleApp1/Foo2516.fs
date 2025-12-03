namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2516 = Foo of Foo2515 | Bar

[<RequireQualifiedAccess>]
module Foo2516 =
    let foo: Foo2516 = Foo2516.Foo Foo2515.foo
