namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo533 = Foo of Foo532 | Bar

[<RequireQualifiedAccess>]
module Foo533 =
    let foo: Foo533 = Foo533.Foo Foo532.foo
