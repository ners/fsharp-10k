namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3248 = Foo of Foo3247 | Bar

[<RequireQualifiedAccess>]
module Foo3248 =
    let foo: Foo3248 = Foo3248.Foo Foo3247.foo
