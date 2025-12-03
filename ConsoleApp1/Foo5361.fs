namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5361 = Foo of Foo5360 | Bar

[<RequireQualifiedAccess>]
module Foo5361 =
    let foo: Foo5361 = Foo5361.Foo Foo5360.foo
