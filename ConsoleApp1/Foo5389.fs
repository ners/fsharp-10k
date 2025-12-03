namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5389 = Foo of Foo5388 | Bar

[<RequireQualifiedAccess>]
module Foo5389 =
    let foo: Foo5389 = Foo5389.Foo Foo5388.foo
