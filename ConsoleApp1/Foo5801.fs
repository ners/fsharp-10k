namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5801 = Foo of Foo5800 | Bar

[<RequireQualifiedAccess>]
module Foo5801 =
    let foo: Foo5801 = Foo5801.Foo Foo5800.foo
