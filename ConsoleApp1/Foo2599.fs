namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2599 = Foo of Foo2598 | Bar

[<RequireQualifiedAccess>]
module Foo2599 =
    let foo: Foo2599 = Foo2599.Foo Foo2598.foo
