namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo362 = Foo of Foo361 | Bar

[<RequireQualifiedAccess>]
module Foo362 =
    let foo: Foo362 = Foo362.Foo Foo361.foo
