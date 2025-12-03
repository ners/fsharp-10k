namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8361 = Foo of Foo8360 | Bar

[<RequireQualifiedAccess>]
module Foo8361 =
    let foo: Foo8361 = Foo8361.Foo Foo8360.foo
