namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2854 = Foo of Foo2853 | Bar

[<RequireQualifiedAccess>]
module Foo2854 =
    let foo: Foo2854 = Foo2854.Foo Foo2853.foo
