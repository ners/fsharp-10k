namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3803 = Foo of Foo3802 | Bar

[<RequireQualifiedAccess>]
module Foo3803 =
    let foo: Foo3803 = Foo3803.Foo Foo3802.foo
