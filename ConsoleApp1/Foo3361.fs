namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3361 = Foo of Foo3360 | Bar

[<RequireQualifiedAccess>]
module Foo3361 =
    let foo: Foo3361 = Foo3361.Foo Foo3360.foo
