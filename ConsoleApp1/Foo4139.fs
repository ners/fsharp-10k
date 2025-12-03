namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4139 = Foo of Foo4138 | Bar

[<RequireQualifiedAccess>]
module Foo4139 =
    let foo: Foo4139 = Foo4139.Foo Foo4138.foo
