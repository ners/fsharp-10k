namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5518 = Foo of Foo5517 | Bar

[<RequireQualifiedAccess>]
module Foo5518 =
    let foo: Foo5518 = Foo5518.Foo Foo5517.foo
