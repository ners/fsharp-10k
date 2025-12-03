namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3954 = Foo of Foo3953 | Bar

[<RequireQualifiedAccess>]
module Foo3954 =
    let foo: Foo3954 = Foo3954.Foo Foo3953.foo
