namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5497 = Foo of Foo5496 | Bar

[<RequireQualifiedAccess>]
module Foo5497 =
    let foo: Foo5497 = Foo5497.Foo Foo5496.foo
