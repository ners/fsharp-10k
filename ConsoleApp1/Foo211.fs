namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo211 = Foo of Foo210 | Bar

[<RequireQualifiedAccess>]
module Foo211 =
    let foo: Foo211 = Foo211.Foo Foo210.foo
