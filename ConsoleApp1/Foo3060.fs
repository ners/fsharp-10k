namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3060 = Foo of Foo3059 | Bar

[<RequireQualifiedAccess>]
module Foo3060 =
    let foo: Foo3060 = Foo3060.Foo Foo3059.foo
