namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5180 = Foo of Foo5179 | Bar

[<RequireQualifiedAccess>]
module Foo5180 =
    let foo: Foo5180 = Foo5180.Foo Foo5179.foo
