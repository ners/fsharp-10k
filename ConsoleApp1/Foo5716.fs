namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5716 = Foo of Foo5715 | Bar

[<RequireQualifiedAccess>]
module Foo5716 =
    let foo: Foo5716 = Foo5716.Foo Foo5715.foo
