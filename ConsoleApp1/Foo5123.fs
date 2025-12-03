namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5123 = Foo of Foo5122 | Bar

[<RequireQualifiedAccess>]
module Foo5123 =
    let foo: Foo5123 = Foo5123.Foo Foo5122.foo
