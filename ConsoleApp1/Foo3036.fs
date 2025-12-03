namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3036 = Foo of Foo3035 | Bar

[<RequireQualifiedAccess>]
module Foo3036 =
    let foo: Foo3036 = Foo3036.Foo Foo3035.foo
