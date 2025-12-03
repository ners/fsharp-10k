namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5561 = Foo of Foo5560 | Bar

[<RequireQualifiedAccess>]
module Foo5561 =
    let foo: Foo5561 = Foo5561.Foo Foo5560.foo
