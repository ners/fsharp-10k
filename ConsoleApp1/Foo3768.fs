namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3768 = Foo of Foo3767 | Bar

[<RequireQualifiedAccess>]
module Foo3768 =
    let foo: Foo3768 = Foo3768.Foo Foo3767.foo
