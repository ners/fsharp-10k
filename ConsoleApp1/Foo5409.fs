namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5409 = Foo of Foo5408 | Bar

[<RequireQualifiedAccess>]
module Foo5409 =
    let foo: Foo5409 = Foo5409.Foo Foo5408.foo
