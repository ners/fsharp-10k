namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo45 = Foo of Foo44 | Bar

[<RequireQualifiedAccess>]
module Foo45 =
    let foo: Foo45 = Foo45.Foo Foo44.foo
