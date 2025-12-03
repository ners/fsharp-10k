namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5538 = Foo of Foo5537 | Bar

[<RequireQualifiedAccess>]
module Foo5538 =
    let foo: Foo5538 = Foo5538.Foo Foo5537.foo
