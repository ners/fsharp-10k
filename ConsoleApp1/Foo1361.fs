namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1361 = Foo of Foo1360 | Bar

[<RequireQualifiedAccess>]
module Foo1361 =
    let foo: Foo1361 = Foo1361.Foo Foo1360.foo
