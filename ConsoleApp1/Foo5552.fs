namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5552 = Foo of Foo5551 | Bar

[<RequireQualifiedAccess>]
module Foo5552 =
    let foo: Foo5552 = Foo5552.Foo Foo5551.foo
