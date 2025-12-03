namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5667 = Foo of Foo5666 | Bar

[<RequireQualifiedAccess>]
module Foo5667 =
    let foo: Foo5667 = Foo5667.Foo Foo5666.foo
