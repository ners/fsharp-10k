namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo63 = Foo of Foo62 | Bar

[<RequireQualifiedAccess>]
module Foo63 =
    let foo: Foo63 = Foo63.Foo Foo62.foo
