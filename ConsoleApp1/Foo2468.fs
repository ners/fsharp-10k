namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2468 = Foo of Foo2467 | Bar

[<RequireQualifiedAccess>]
module Foo2468 =
    let foo: Foo2468 = Foo2468.Foo Foo2467.foo
