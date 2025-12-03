namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5420 = Foo of Foo5419 | Bar

[<RequireQualifiedAccess>]
module Foo5420 =
    let foo: Foo5420 = Foo5420.Foo Foo5419.foo
