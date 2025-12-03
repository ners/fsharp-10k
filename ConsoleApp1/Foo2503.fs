namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2503 = Foo of Foo2502 | Bar

[<RequireQualifiedAccess>]
module Foo2503 =
    let foo: Foo2503 = Foo2503.Foo Foo2502.foo
