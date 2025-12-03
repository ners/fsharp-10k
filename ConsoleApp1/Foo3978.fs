namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3978 = Foo of Foo3977 | Bar

[<RequireQualifiedAccess>]
module Foo3978 =
    let foo: Foo3978 = Foo3978.Foo Foo3977.foo
