namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2473 = Foo of Foo2472 | Bar

[<RequireQualifiedAccess>]
module Foo2473 =
    let foo: Foo2473 = Foo2473.Foo Foo2472.foo
