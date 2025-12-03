namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5329 = Foo of Foo5328 | Bar

[<RequireQualifiedAccess>]
module Foo5329 =
    let foo: Foo5329 = Foo5329.Foo Foo5328.foo
