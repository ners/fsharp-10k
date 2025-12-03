namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5494 = Foo of Foo5493 | Bar

[<RequireQualifiedAccess>]
module Foo5494 =
    let foo: Foo5494 = Foo5494.Foo Foo5493.foo
