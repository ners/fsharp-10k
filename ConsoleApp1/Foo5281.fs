namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5281 = Foo of Foo5280 | Bar

[<RequireQualifiedAccess>]
module Foo5281 =
    let foo: Foo5281 = Foo5281.Foo Foo5280.foo
