namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5 = Foo of Foo4 | Bar

[<RequireQualifiedAccess>]
module Foo5 =
    let foo: Foo5 = Foo5.Foo Foo4.foo
