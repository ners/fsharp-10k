namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2066 = Foo of Foo2065 | Bar

[<RequireQualifiedAccess>]
module Foo2066 =
    let foo: Foo2066 = Foo2066.Foo Foo2065.foo
