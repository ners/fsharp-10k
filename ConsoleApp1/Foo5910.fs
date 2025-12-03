namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5910 = Foo of Foo5909 | Bar

[<RequireQualifiedAccess>]
module Foo5910 =
    let foo: Foo5910 = Foo5910.Foo Foo5909.foo
