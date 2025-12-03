namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6361 = Foo of Foo6360 | Bar

[<RequireQualifiedAccess>]
module Foo6361 =
    let foo: Foo6361 = Foo6361.Foo Foo6360.foo
