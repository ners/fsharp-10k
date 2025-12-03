namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2107 = Foo of Foo2106 | Bar

[<RequireQualifiedAccess>]
module Foo2107 =
    let foo: Foo2107 = Foo2107.Foo Foo2106.foo
