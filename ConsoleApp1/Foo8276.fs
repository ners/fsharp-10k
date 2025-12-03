namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8276 = Foo of Foo8275 | Bar

[<RequireQualifiedAccess>]
module Foo8276 =
    let foo: Foo8276 = Foo8276.Foo Foo8275.foo
