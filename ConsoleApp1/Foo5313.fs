namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5313 = Foo of Foo5312 | Bar

[<RequireQualifiedAccess>]
module Foo5313 =
    let foo: Foo5313 = Foo5313.Foo Foo5312.foo
