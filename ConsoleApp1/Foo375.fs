namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo375 = Foo of Foo374 | Bar

[<RequireQualifiedAccess>]
module Foo375 =
    let foo: Foo375 = Foo375.Foo Foo374.foo
