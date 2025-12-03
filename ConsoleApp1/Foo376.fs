namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo376 = Foo of Foo375 | Bar

[<RequireQualifiedAccess>]
module Foo376 =
    let foo: Foo376 = Foo376.Foo Foo375.foo
