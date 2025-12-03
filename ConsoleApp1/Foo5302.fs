namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5302 = Foo of Foo5301 | Bar

[<RequireQualifiedAccess>]
module Foo5302 =
    let foo: Foo5302 = Foo5302.Foo Foo5301.foo
