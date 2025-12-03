namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3330 = Foo of Foo3329 | Bar

[<RequireQualifiedAccess>]
module Foo3330 =
    let foo: Foo3330 = Foo3330.Foo Foo3329.foo
