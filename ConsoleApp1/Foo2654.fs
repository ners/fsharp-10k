namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2654 = Foo of Foo2653 | Bar

[<RequireQualifiedAccess>]
module Foo2654 =
    let foo: Foo2654 = Foo2654.Foo Foo2653.foo
