namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9317 = Foo of Foo9316 | Bar

[<RequireQualifiedAccess>]
module Foo9317 =
    let foo: Foo9317 = Foo9317.Foo Foo9316.foo
