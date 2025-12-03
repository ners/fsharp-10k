namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo391 = Foo of Foo390 | Bar

[<RequireQualifiedAccess>]
module Foo391 =
    let foo: Foo391 = Foo391.Foo Foo390.foo
