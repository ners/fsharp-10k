namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5365 = Foo of Foo5364 | Bar

[<RequireQualifiedAccess>]
module Foo5365 =
    let foo: Foo5365 = Foo5365.Foo Foo5364.foo
