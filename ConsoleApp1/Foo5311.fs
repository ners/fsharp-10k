namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5311 = Foo of Foo5310 | Bar

[<RequireQualifiedAccess>]
module Foo5311 =
    let foo: Foo5311 = Foo5311.Foo Foo5310.foo
