namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5216 = Foo of Foo5215 | Bar

[<RequireQualifiedAccess>]
module Foo5216 =
    let foo: Foo5216 = Foo5216.Foo Foo5215.foo
