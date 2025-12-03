namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5350 = Foo of Foo5349 | Bar

[<RequireQualifiedAccess>]
module Foo5350 =
    let foo: Foo5350 = Foo5350.Foo Foo5349.foo
