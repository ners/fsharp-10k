namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5539 = Foo of Foo5538 | Bar

[<RequireQualifiedAccess>]
module Foo5539 =
    let foo: Foo5539 = Foo5539.Foo Foo5538.foo
