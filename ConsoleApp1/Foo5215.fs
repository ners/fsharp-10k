namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5215 = Foo of Foo5214 | Bar

[<RequireQualifiedAccess>]
module Foo5215 =
    let foo: Foo5215 = Foo5215.Foo Foo5214.foo
