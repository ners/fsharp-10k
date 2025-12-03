namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3397 = Foo of Foo3396 | Bar

[<RequireQualifiedAccess>]
module Foo3397 =
    let foo: Foo3397 = Foo3397.Foo Foo3396.foo
