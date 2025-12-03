namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4254 = Foo of Foo4253 | Bar

[<RequireQualifiedAccess>]
module Foo4254 =
    let foo: Foo4254 = Foo4254.Foo Foo4253.foo
