namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4527 = Foo of Foo4526 | Bar

[<RequireQualifiedAccess>]
module Foo4527 =
    let foo: Foo4527 = Foo4527.Foo Foo4526.foo
