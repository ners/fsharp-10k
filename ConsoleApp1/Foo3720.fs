namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3720 = Foo of Foo3719 | Bar

[<RequireQualifiedAccess>]
module Foo3720 =
    let foo: Foo3720 = Foo3720.Foo Foo3719.foo
