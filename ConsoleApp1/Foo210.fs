namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo210 = Foo of Foo209 | Bar

[<RequireQualifiedAccess>]
module Foo210 =
    let foo: Foo210 = Foo210.Foo Foo209.foo
