namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8474 = Foo of Foo8473 | Bar

[<RequireQualifiedAccess>]
module Foo8474 =
    let foo: Foo8474 = Foo8474.Foo Foo8473.foo
