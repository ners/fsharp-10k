namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5781 = Foo of Foo5780 | Bar

[<RequireQualifiedAccess>]
module Foo5781 =
    let foo: Foo5781 = Foo5781.Foo Foo5780.foo
