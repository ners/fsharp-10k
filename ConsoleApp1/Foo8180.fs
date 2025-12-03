namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8180 = Foo of Foo8179 | Bar

[<RequireQualifiedAccess>]
module Foo8180 =
    let foo: Foo8180 = Foo8180.Foo Foo8179.foo
