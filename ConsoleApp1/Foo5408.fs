namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5408 = Foo of Foo5407 | Bar

[<RequireQualifiedAccess>]
module Foo5408 =
    let foo: Foo5408 = Foo5408.Foo Foo5407.foo
