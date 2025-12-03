namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo54 = Foo of Foo53 | Bar

[<RequireQualifiedAccess>]
module Foo54 =
    let foo: Foo54 = Foo54.Foo Foo53.foo
