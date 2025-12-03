namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo791 = Foo of Foo790 | Bar

[<RequireQualifiedAccess>]
module Foo791 =
    let foo: Foo791 = Foo791.Foo Foo790.foo
