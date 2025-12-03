namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5145 = Foo of Foo5144 | Bar

[<RequireQualifiedAccess>]
module Foo5145 =
    let foo: Foo5145 = Foo5145.Foo Foo5144.foo
