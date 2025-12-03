namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8833 = Foo of Foo8832 | Bar

[<RequireQualifiedAccess>]
module Foo8833 =
    let foo: Foo8833 = Foo8833.Foo Foo8832.foo
