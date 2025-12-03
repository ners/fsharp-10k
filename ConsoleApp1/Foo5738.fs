namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5738 = Foo of Foo5737 | Bar

[<RequireQualifiedAccess>]
module Foo5738 =
    let foo: Foo5738 = Foo5738.Foo Foo5737.foo
