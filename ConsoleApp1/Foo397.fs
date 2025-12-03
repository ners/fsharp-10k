namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo397 = Foo of Foo396 | Bar

[<RequireQualifiedAccess>]
module Foo397 =
    let foo: Foo397 = Foo397.Foo Foo396.foo
