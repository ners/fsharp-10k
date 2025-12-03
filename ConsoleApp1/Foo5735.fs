namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5735 = Foo of Foo5734 | Bar

[<RequireQualifiedAccess>]
module Foo5735 =
    let foo: Foo5735 = Foo5735.Foo Foo5734.foo
