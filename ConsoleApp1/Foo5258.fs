namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5258 = Foo of Foo5257 | Bar

[<RequireQualifiedAccess>]
module Foo5258 =
    let foo: Foo5258 = Foo5258.Foo Foo5257.foo
