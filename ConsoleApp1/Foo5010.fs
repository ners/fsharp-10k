namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5010 = Foo of Foo5009 | Bar

[<RequireQualifiedAccess>]
module Foo5010 =
    let foo: Foo5010 = Foo5010.Foo Foo5009.foo
