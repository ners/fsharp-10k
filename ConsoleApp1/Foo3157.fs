namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3157 = Foo of Foo3156 | Bar

[<RequireQualifiedAccess>]
module Foo3157 =
    let foo: Foo3157 = Foo3157.Foo Foo3156.foo
