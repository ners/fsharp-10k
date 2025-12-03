namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5210 = Foo of Foo5209 | Bar

[<RequireQualifiedAccess>]
module Foo5210 =
    let foo: Foo5210 = Foo5210.Foo Foo5209.foo
