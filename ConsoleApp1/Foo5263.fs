namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5263 = Foo of Foo5262 | Bar

[<RequireQualifiedAccess>]
module Foo5263 =
    let foo: Foo5263 = Foo5263.Foo Foo5262.foo
