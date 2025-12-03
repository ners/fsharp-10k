namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5739 = Foo of Foo5738 | Bar

[<RequireQualifiedAccess>]
module Foo5739 =
    let foo: Foo5739 = Foo5739.Foo Foo5738.foo
