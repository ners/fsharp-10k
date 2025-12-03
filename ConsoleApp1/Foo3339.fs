namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3339 = Foo of Foo3338 | Bar

[<RequireQualifiedAccess>]
module Foo3339 =
    let foo: Foo3339 = Foo3339.Foo Foo3338.foo
