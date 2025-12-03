namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5645 = Foo of Foo5644 | Bar

[<RequireQualifiedAccess>]
module Foo5645 =
    let foo: Foo5645 = Foo5645.Foo Foo5644.foo
