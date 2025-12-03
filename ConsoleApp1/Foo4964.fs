namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4964 = Foo of Foo4963 | Bar

[<RequireQualifiedAccess>]
module Foo4964 =
    let foo: Foo4964 = Foo4964.Foo Foo4963.foo
