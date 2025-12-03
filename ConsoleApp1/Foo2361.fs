namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2361 = Foo of Foo2360 | Bar

[<RequireQualifiedAccess>]
module Foo2361 =
    let foo: Foo2361 = Foo2361.Foo Foo2360.foo
