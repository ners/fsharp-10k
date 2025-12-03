namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo39 = Foo of Foo38 | Bar

[<RequireQualifiedAccess>]
module Foo39 =
    let foo: Foo39 = Foo39.Foo Foo38.foo
