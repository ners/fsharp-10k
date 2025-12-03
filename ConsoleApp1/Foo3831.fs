namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3831 = Foo of Foo3830 | Bar

[<RequireQualifiedAccess>]
module Foo3831 =
    let foo: Foo3831 = Foo3831.Foo Foo3830.foo
