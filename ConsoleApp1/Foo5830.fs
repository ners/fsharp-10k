namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5830 = Foo of Foo5829 | Bar

[<RequireQualifiedAccess>]
module Foo5830 =
    let foo: Foo5830 = Foo5830.Foo Foo5829.foo
