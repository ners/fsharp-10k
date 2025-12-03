namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3613 = Foo of Foo3612 | Bar

[<RequireQualifiedAccess>]
module Foo3613 =
    let foo: Foo3613 = Foo3613.Foo Foo3612.foo
