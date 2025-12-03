namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8401 = Foo of Foo8400 | Bar

[<RequireQualifiedAccess>]
module Foo8401 =
    let foo: Foo8401 = Foo8401.Foo Foo8400.foo
