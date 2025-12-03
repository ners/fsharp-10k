namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5486 = Foo of Foo5485 | Bar

[<RequireQualifiedAccess>]
module Foo5486 =
    let foo: Foo5486 = Foo5486.Foo Foo5485.foo
