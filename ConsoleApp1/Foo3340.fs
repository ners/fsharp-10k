namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3340 = Foo of Foo3339 | Bar

[<RequireQualifiedAccess>]
module Foo3340 =
    let foo: Foo3340 = Foo3340.Foo Foo3339.foo
