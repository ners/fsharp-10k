namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5109 = Foo of Foo5108 | Bar

[<RequireQualifiedAccess>]
module Foo5109 =
    let foo: Foo5109 = Foo5109.Foo Foo5108.foo
