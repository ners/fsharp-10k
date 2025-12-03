namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8265 = Foo of Foo8264 | Bar

[<RequireQualifiedAccess>]
module Foo8265 =
    let foo: Foo8265 = Foo8265.Foo Foo8264.foo
