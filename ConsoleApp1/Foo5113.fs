namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5113 = Foo of Foo5112 | Bar

[<RequireQualifiedAccess>]
module Foo5113 =
    let foo: Foo5113 = Foo5113.Foo Foo5112.foo
