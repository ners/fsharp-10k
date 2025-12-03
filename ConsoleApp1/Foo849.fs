namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo849 = Foo of Foo848 | Bar

[<RequireQualifiedAccess>]
module Foo849 =
    let foo: Foo849 = Foo849.Foo Foo848.foo
