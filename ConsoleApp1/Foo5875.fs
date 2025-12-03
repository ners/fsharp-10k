namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5875 = Foo of Foo5874 | Bar

[<RequireQualifiedAccess>]
module Foo5875 =
    let foo: Foo5875 = Foo5875.Foo Foo5874.foo
