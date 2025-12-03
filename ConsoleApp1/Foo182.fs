namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo182 = Foo of Foo181 | Bar

[<RequireQualifiedAccess>]
module Foo182 =
    let foo: Foo182 = Foo182.Foo Foo181.foo
