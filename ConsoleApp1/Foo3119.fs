namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3119 = Foo of Foo3118 | Bar

[<RequireQualifiedAccess>]
module Foo3119 =
    let foo: Foo3119 = Foo3119.Foo Foo3118.foo
