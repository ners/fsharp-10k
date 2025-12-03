namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5504 = Foo of Foo5503 | Bar

[<RequireQualifiedAccess>]
module Foo5504 =
    let foo: Foo5504 = Foo5504.Foo Foo5503.foo
