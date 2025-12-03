namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5442 = Foo of Foo5441 | Bar

[<RequireQualifiedAccess>]
module Foo5442 =
    let foo: Foo5442 = Foo5442.Foo Foo5441.foo
