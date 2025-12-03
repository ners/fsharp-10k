namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5503 = Foo of Foo5502 | Bar

[<RequireQualifiedAccess>]
module Foo5503 =
    let foo: Foo5503 = Foo5503.Foo Foo5502.foo
