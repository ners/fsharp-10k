namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3181 = Foo of Foo3180 | Bar

[<RequireQualifiedAccess>]
module Foo3181 =
    let foo: Foo3181 = Foo3181.Foo Foo3180.foo
