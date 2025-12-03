namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8580 = Foo of Foo8579 | Bar

[<RequireQualifiedAccess>]
module Foo8580 =
    let foo: Foo8580 = Foo8580.Foo Foo8579.foo
