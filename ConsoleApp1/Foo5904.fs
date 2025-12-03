namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5904 = Foo of Foo5903 | Bar

[<RequireQualifiedAccess>]
module Foo5904 =
    let foo: Foo5904 = Foo5904.Foo Foo5903.foo
