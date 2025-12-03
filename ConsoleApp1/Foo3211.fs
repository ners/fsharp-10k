namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3211 = Foo of Foo3210 | Bar

[<RequireQualifiedAccess>]
module Foo3211 =
    let foo: Foo3211 = Foo3211.Foo Foo3210.foo
