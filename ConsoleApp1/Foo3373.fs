namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3373 = Foo of Foo3372 | Bar

[<RequireQualifiedAccess>]
module Foo3373 =
    let foo: Foo3373 = Foo3373.Foo Foo3372.foo
