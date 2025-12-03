namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9362 = Foo of Foo9361 | Bar

[<RequireQualifiedAccess>]
module Foo9362 =
    let foo: Foo9362 = Foo9362.Foo Foo9361.foo
