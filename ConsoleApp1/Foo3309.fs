namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3309 = Foo of Foo3308 | Bar

[<RequireQualifiedAccess>]
module Foo3309 =
    let foo: Foo3309 = Foo3309.Foo Foo3308.foo
