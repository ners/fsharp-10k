namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3832 = Foo of Foo3831 | Bar

[<RequireQualifiedAccess>]
module Foo3832 =
    let foo: Foo3832 = Foo3832.Foo Foo3831.foo
