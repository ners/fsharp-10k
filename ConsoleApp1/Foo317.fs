namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo317 = Foo of Foo316 | Bar

[<RequireQualifiedAccess>]
module Foo317 =
    let foo: Foo317 = Foo317.Foo Foo316.foo
