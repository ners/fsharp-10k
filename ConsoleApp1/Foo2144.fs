namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2144 = Foo of Foo2143 | Bar

[<RequireQualifiedAccess>]
module Foo2144 =
    let foo: Foo2144 = Foo2144.Foo Foo2143.foo
