namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8519 = Foo of Foo8518 | Bar

[<RequireQualifiedAccess>]
module Foo8519 =
    let foo: Foo8519 = Foo8519.Foo Foo8518.foo
