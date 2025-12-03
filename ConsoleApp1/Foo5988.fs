namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5988 = Foo of Foo5987 | Bar

[<RequireQualifiedAccess>]
module Foo5988 =
    let foo: Foo5988 = Foo5988.Foo Foo5987.foo
