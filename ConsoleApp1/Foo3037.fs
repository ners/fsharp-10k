namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3037 = Foo of Foo3036 | Bar

[<RequireQualifiedAccess>]
module Foo3037 =
    let foo: Foo3037 = Foo3037.Foo Foo3036.foo
