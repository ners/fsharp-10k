namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5789 = Foo of Foo5788 | Bar

[<RequireQualifiedAccess>]
module Foo5789 =
    let foo: Foo5789 = Foo5789.Foo Foo5788.foo
