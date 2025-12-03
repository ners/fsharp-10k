namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2362 = Foo of Foo2361 | Bar

[<RequireQualifiedAccess>]
module Foo2362 =
    let foo: Foo2362 = Foo2362.Foo Foo2361.foo
