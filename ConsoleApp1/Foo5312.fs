namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5312 = Foo of Foo5311 | Bar

[<RequireQualifiedAccess>]
module Foo5312 =
    let foo: Foo5312 = Foo5312.Foo Foo5311.foo
