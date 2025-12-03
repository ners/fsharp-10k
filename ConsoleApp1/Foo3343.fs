namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3343 = Foo of Foo3342 | Bar

[<RequireQualifiedAccess>]
module Foo3343 =
    let foo: Foo3343 = Foo3343.Foo Foo3342.foo
