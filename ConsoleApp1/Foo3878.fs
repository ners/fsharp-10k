namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3878 = Foo of Foo3877 | Bar

[<RequireQualifiedAccess>]
module Foo3878 =
    let foo: Foo3878 = Foo3878.Foo Foo3877.foo
