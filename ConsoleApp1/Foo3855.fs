namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3855 = Foo of Foo3854 | Bar

[<RequireQualifiedAccess>]
module Foo3855 =
    let foo: Foo3855 = Foo3855.Foo Foo3854.foo
