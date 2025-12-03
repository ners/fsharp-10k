namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3053 = Foo of Foo3052 | Bar

[<RequireQualifiedAccess>]
module Foo3053 =
    let foo: Foo3053 = Foo3053.Foo Foo3052.foo
