namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3277 = Foo of Foo3276 | Bar

[<RequireQualifiedAccess>]
module Foo3277 =
    let foo: Foo3277 = Foo3277.Foo Foo3276.foo
