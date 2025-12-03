namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3729 = Foo of Foo3728 | Bar

[<RequireQualifiedAccess>]
module Foo3729 =
    let foo: Foo3729 = Foo3729.Foo Foo3728.foo
