namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3295 = Foo of Foo3294 | Bar

[<RequireQualifiedAccess>]
module Foo3295 =
    let foo: Foo3295 = Foo3295.Foo Foo3294.foo
