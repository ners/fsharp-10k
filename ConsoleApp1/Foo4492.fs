namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4492 = Foo of Foo4491 | Bar

[<RequireQualifiedAccess>]
module Foo4492 =
    let foo: Foo4492 = Foo4492.Foo Foo4491.foo
