namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8663 = Foo of Foo8662 | Bar

[<RequireQualifiedAccess>]
module Foo8663 =
    let foo: Foo8663 = Foo8663.Foo Foo8662.foo
