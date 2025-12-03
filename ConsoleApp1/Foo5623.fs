namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5623 = Foo of Foo5622 | Bar

[<RequireQualifiedAccess>]
module Foo5623 =
    let foo: Foo5623 = Foo5623.Foo Foo5622.foo
