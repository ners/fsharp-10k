namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5779 = Foo of Foo5778 | Bar

[<RequireQualifiedAccess>]
module Foo5779 =
    let foo: Foo5779 = Foo5779.Foo Foo5778.foo
