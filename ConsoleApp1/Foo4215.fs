namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4215 = Foo of Foo4214 | Bar

[<RequireQualifiedAccess>]
module Foo4215 =
    let foo: Foo4215 = Foo4215.Foo Foo4214.foo
