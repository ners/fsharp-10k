namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4534 = Foo of Foo4533 | Bar

[<RequireQualifiedAccess>]
module Foo4534 =
    let foo: Foo4534 = Foo4534.Foo Foo4533.foo
