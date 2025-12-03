namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8598 = Foo of Foo8597 | Bar

[<RequireQualifiedAccess>]
module Foo8598 =
    let foo: Foo8598 = Foo8598.Foo Foo8597.foo
