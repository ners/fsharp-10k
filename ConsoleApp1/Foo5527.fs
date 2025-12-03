namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5527 = Foo of Foo5526 | Bar

[<RequireQualifiedAccess>]
module Foo5527 =
    let foo: Foo5527 = Foo5527.Foo Foo5526.foo
