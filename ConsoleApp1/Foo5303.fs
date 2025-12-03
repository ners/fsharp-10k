namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5303 = Foo of Foo5302 | Bar

[<RequireQualifiedAccess>]
module Foo5303 =
    let foo: Foo5303 = Foo5303.Foo Foo5302.foo
