namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4355 = Foo of Foo4354 | Bar

[<RequireQualifiedAccess>]
module Foo4355 =
    let foo: Foo4355 = Foo4355.Foo Foo4354.foo
