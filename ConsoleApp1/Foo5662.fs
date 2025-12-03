namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5662 = Foo of Foo5661 | Bar

[<RequireQualifiedAccess>]
module Foo5662 =
    let foo: Foo5662 = Foo5662.Foo Foo5661.foo
