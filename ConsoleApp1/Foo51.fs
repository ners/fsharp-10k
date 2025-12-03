namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo51 = Foo of Foo50 | Bar

[<RequireQualifiedAccess>]
module Foo51 =
    let foo: Foo51 = Foo51.Foo Foo50.foo
