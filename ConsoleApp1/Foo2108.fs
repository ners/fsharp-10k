namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2108 = Foo of Foo2107 | Bar

[<RequireQualifiedAccess>]
module Foo2108 =
    let foo: Foo2108 = Foo2108.Foo Foo2107.foo
