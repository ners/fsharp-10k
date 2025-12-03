namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5158 = Foo of Foo5157 | Bar

[<RequireQualifiedAccess>]
module Foo5158 =
    let foo: Foo5158 = Foo5158.Foo Foo5157.foo
