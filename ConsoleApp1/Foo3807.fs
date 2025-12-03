namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3807 = Foo of Foo3806 | Bar

[<RequireQualifiedAccess>]
module Foo3807 =
    let foo: Foo3807 = Foo3807.Foo Foo3806.foo
