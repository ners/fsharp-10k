namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5986 = Foo of Foo5985 | Bar

[<RequireQualifiedAccess>]
module Foo5986 =
    let foo: Foo5986 = Foo5986.Foo Foo5985.foo
