namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5695 = Foo of Foo5694 | Bar

[<RequireQualifiedAccess>]
module Foo5695 =
    let foo: Foo5695 = Foo5695.Foo Foo5694.foo
