namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3422 = Foo of Foo3421 | Bar

[<RequireQualifiedAccess>]
module Foo3422 =
    let foo: Foo3422 = Foo3422.Foo Foo3421.foo
