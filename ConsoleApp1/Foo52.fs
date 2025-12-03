namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo52 = Foo of Foo51 | Bar

[<RequireQualifiedAccess>]
module Foo52 =
    let foo: Foo52 = Foo52.Foo Foo51.foo
