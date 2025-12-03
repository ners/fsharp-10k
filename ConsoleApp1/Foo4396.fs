namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4396 = Foo of Foo4395 | Bar

[<RequireQualifiedAccess>]
module Foo4396 =
    let foo: Foo4396 = Foo4396.Foo Foo4395.foo
