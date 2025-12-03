namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5277 = Foo of Foo5276 | Bar

[<RequireQualifiedAccess>]
module Foo5277 =
    let foo: Foo5277 = Foo5277.Foo Foo5276.foo
