namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo811 = Foo of Foo810 | Bar

[<RequireQualifiedAccess>]
module Foo811 =
    let foo: Foo811 = Foo811.Foo Foo810.foo
