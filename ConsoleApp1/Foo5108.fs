namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5108 = Foo of Foo5107 | Bar

[<RequireQualifiedAccess>]
module Foo5108 =
    let foo: Foo5108 = Foo5108.Foo Foo5107.foo
