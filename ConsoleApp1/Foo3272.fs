namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3272 = Foo of Foo3271 | Bar

[<RequireQualifiedAccess>]
module Foo3272 =
    let foo: Foo3272 = Foo3272.Foo Foo3271.foo
