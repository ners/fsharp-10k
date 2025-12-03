namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo248 = Foo of Foo247 | Bar

[<RequireQualifiedAccess>]
module Foo248 =
    let foo: Foo248 = Foo248.Foo Foo247.foo
