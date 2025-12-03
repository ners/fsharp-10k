namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5666 = Foo of Foo5665 | Bar

[<RequireQualifiedAccess>]
module Foo5666 =
    let foo: Foo5666 = Foo5666.Foo Foo5665.foo
