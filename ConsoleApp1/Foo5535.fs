namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5535 = Foo of Foo5534 | Bar

[<RequireQualifiedAccess>]
module Foo5535 =
    let foo: Foo5535 = Foo5535.Foo Foo5534.foo
