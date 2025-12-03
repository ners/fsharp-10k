namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5468 = Foo of Foo5467 | Bar

[<RequireQualifiedAccess>]
module Foo5468 =
    let foo: Foo5468 = Foo5468.Foo Foo5467.foo
