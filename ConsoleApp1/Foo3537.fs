namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3537 = Foo of Foo3536 | Bar

[<RequireQualifiedAccess>]
module Foo3537 =
    let foo: Foo3537 = Foo3537.Foo Foo3536.foo
