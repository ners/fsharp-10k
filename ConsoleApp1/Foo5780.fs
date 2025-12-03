namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5780 = Foo of Foo5779 | Bar

[<RequireQualifiedAccess>]
module Foo5780 =
    let foo: Foo5780 = Foo5780.Foo Foo5779.foo
