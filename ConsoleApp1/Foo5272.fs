namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5272 = Foo of Foo5271 | Bar

[<RequireQualifiedAccess>]
module Foo5272 =
    let foo: Foo5272 = Foo5272.Foo Foo5271.foo
