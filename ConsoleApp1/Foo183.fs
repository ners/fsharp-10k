namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo183 = Foo of Foo182 | Bar

[<RequireQualifiedAccess>]
module Foo183 =
    let foo: Foo183 = Foo183.Foo Foo182.foo
