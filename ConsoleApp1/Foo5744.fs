namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5744 = Foo of Foo5743 | Bar

[<RequireQualifiedAccess>]
module Foo5744 =
    let foo: Foo5744 = Foo5744.Foo Foo5743.foo
