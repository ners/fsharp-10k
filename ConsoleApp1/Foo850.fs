namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo850 = Foo of Foo849 | Bar

[<RequireQualifiedAccess>]
module Foo850 =
    let foo: Foo850 = Foo850.Foo Foo849.foo
