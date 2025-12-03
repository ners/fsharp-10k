namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3536 = Foo of Foo3535 | Bar

[<RequireQualifiedAccess>]
module Foo3536 =
    let foo: Foo3536 = Foo3536.Foo Foo3535.foo
