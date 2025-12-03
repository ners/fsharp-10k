namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3285 = Foo of Foo3284 | Bar

[<RequireQualifiedAccess>]
module Foo3285 =
    let foo: Foo3285 = Foo3285.Foo Foo3284.foo
