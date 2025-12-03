namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5717 = Foo of Foo5716 | Bar

[<RequireQualifiedAccess>]
module Foo5717 =
    let foo: Foo5717 = Foo5717.Foo Foo5716.foo
