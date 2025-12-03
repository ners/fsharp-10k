namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3182 = Foo of Foo3181 | Bar

[<RequireQualifiedAccess>]
module Foo3182 =
    let foo: Foo3182 = Foo3182.Foo Foo3181.foo
