namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3979 = Foo of Foo3978 | Bar

[<RequireQualifiedAccess>]
module Foo3979 =
    let foo: Foo3979 = Foo3979.Foo Foo3978.foo
