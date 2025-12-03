namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5925 = Foo of Foo5924 | Bar

[<RequireQualifiedAccess>]
module Foo5925 =
    let foo: Foo5925 = Foo5925.Foo Foo5924.foo
