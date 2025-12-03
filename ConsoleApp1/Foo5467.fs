namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5467 = Foo of Foo5466 | Bar

[<RequireQualifiedAccess>]
module Foo5467 =
    let foo: Foo5467 = Foo5467.Foo Foo5466.foo
