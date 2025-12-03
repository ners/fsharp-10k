namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5385 = Foo of Foo5384 | Bar

[<RequireQualifiedAccess>]
module Foo5385 =
    let foo: Foo5385 = Foo5385.Foo Foo5384.foo
