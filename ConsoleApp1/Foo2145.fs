namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2145 = Foo of Foo2144 | Bar

[<RequireQualifiedAccess>]
module Foo2145 =
    let foo: Foo2145 = Foo2145.Foo Foo2144.foo
