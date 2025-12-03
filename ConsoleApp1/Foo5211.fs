namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5211 = Foo of Foo5210 | Bar

[<RequireQualifiedAccess>]
module Foo5211 =
    let foo: Foo5211 = Foo5211.Foo Foo5210.foo
