namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4528 = Foo of Foo4527 | Bar

[<RequireQualifiedAccess>]
module Foo4528 =
    let foo: Foo4528 = Foo4528.Foo Foo4527.foo
