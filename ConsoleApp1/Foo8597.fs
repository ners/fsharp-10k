namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8597 = Foo of Foo8596 | Bar

[<RequireQualifiedAccess>]
module Foo8597 =
    let foo: Foo8597 = Foo8597.Foo Foo8596.foo
