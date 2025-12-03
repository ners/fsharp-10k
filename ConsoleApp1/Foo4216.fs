namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4216 = Foo of Foo4215 | Bar

[<RequireQualifiedAccess>]
module Foo4216 =
    let foo: Foo4216 = Foo4216.Foo Foo4215.foo
