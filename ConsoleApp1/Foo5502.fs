namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5502 = Foo of Foo5501 | Bar

[<RequireQualifiedAccess>]
module Foo5502 =
    let foo: Foo5502 = Foo5502.Foo Foo5501.foo
