namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2657 = Foo of Foo2656 | Bar

[<RequireQualifiedAccess>]
module Foo2657 =
    let foo: Foo2657 = Foo2657.Foo Foo2656.foo
