namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5491 = Foo of Foo5490 | Bar

[<RequireQualifiedAccess>]
module Foo5491 =
    let foo: Foo5491 = Foo5491.Foo Foo5490.foo
