namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3342 = Foo of Foo3341 | Bar

[<RequireQualifiedAccess>]
module Foo3342 =
    let foo: Foo3342 = Foo3342.Foo Foo3341.foo
