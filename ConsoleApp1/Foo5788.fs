namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5788 = Foo of Foo5787 | Bar

[<RequireQualifiedAccess>]
module Foo5788 =
    let foo: Foo5788 = Foo5788.Foo Foo5787.foo
