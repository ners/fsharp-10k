namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5646 = Foo of Foo5645 | Bar

[<RequireQualifiedAccess>]
module Foo5646 =
    let foo: Foo5646 = Foo5646.Foo Foo5645.foo
