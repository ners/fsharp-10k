namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3239 = Foo of Foo3238 | Bar

[<RequireQualifiedAccess>]
module Foo3239 =
    let foo: Foo3239 = Foo3239.Foo Foo3238.foo
