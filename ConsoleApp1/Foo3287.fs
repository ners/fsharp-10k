namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3287 = Foo of Foo3286 | Bar

[<RequireQualifiedAccess>]
module Foo3287 =
    let foo: Foo3287 = Foo3287.Foo Foo3286.foo
