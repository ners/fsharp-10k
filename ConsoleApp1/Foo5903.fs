namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5903 = Foo of Foo5902 | Bar

[<RequireQualifiedAccess>]
module Foo5903 =
    let foo: Foo5903 = Foo5903.Foo Foo5902.foo
