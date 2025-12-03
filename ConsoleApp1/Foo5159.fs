namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5159 = Foo of Foo5158 | Bar

[<RequireQualifiedAccess>]
module Foo5159 =
    let foo: Foo5159 = Foo5159.Foo Foo5158.foo
