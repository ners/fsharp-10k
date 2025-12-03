namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3054 = Foo of Foo3053 | Bar

[<RequireQualifiedAccess>]
module Foo3054 =
    let foo: Foo3054 = Foo3054.Foo Foo3053.foo
