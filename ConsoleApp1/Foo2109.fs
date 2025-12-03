namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2109 = Foo of Foo2108 | Bar

[<RequireQualifiedAccess>]
module Foo2109 =
    let foo: Foo2109 = Foo2109.Foo Foo2108.foo
