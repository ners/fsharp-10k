namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3284 = Foo of Foo3283 | Bar

[<RequireQualifiedAccess>]
module Foo3284 =
    let foo: Foo3284 = Foo3284.Foo Foo3283.foo
