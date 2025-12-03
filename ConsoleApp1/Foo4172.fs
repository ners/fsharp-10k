namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4172 = Foo of Foo4171 | Bar

[<RequireQualifiedAccess>]
module Foo4172 =
    let foo: Foo4172 = Foo4172.Foo Foo4171.foo
