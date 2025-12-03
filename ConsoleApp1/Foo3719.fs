namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3719 = Foo of Foo3718 | Bar

[<RequireQualifiedAccess>]
module Foo3719 =
    let foo: Foo3719 = Foo3719.Foo Foo3718.foo
