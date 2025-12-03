namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5363 = Foo of Foo5362 | Bar

[<RequireQualifiedAccess>]
module Foo5363 =
    let foo: Foo5363 = Foo5363.Foo Foo5362.foo
