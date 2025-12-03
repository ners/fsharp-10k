namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo80 = Foo of Foo79 | Bar

[<RequireQualifiedAccess>]
module Foo80 =
    let foo: Foo80 = Foo80.Foo Foo79.foo
