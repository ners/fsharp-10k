namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo532 = Foo of Foo531 | Bar

[<RequireQualifiedAccess>]
module Foo532 =
    let foo: Foo532 = Foo532.Foo Foo531.foo
