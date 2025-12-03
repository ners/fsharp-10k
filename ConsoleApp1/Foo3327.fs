namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3327 = Foo of Foo3326 | Bar

[<RequireQualifiedAccess>]
module Foo3327 =
    let foo: Foo3327 = Foo3327.Foo Foo3326.foo
