namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8362 = Foo of Foo8361 | Bar

[<RequireQualifiedAccess>]
module Foo8362 =
    let foo: Foo8362 = Foo8362.Foo Foo8361.foo
