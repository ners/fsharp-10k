namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3286 = Foo of Foo3285 | Bar

[<RequireQualifiedAccess>]
module Foo3286 =
    let foo: Foo3286 = Foo3286.Foo Foo3285.foo
