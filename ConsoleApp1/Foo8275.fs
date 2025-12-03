namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8275 = Foo of Foo8274 | Bar

[<RequireQualifiedAccess>]
module Foo8275 =
    let foo: Foo8275 = Foo8275.Foo Foo8274.foo
