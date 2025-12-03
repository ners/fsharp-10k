namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3261 = Foo of Foo3260 | Bar

[<RequireQualifiedAccess>]
module Foo3261 =
    let foo: Foo3261 = Foo3261.Foo Foo3260.foo
