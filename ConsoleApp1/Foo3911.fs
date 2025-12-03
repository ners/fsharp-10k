namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3911 = Foo of Foo3910 | Bar

[<RequireQualifiedAccess>]
module Foo3911 =
    let foo: Foo3911 = Foo3911.Foo Foo3910.foo
