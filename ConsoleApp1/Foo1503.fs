namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1503 = Foo of Foo1502 | Bar

[<RequireQualifiedAccess>]
module Foo1503 =
    let foo: Foo1503 = Foo1503.Foo Foo1502.foo
