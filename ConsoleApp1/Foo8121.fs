namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8121 = Foo of Foo8120 | Bar

[<RequireQualifiedAccess>]
module Foo8121 =
    let foo: Foo8121 = Foo8121.Foo Foo8120.foo
