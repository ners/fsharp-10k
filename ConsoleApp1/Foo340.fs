namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo340 = Foo of Foo339 | Bar

[<RequireQualifiedAccess>]
module Foo340 =
    let foo: Foo340 = Foo340.Foo Foo339.foo
