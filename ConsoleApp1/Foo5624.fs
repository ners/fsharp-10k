namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5624 = Foo of Foo5623 | Bar

[<RequireQualifiedAccess>]
module Foo5624 =
    let foo: Foo5624 = Foo5624.Foo Foo5623.foo
