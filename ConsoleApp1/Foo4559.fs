namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4559 = Foo of Foo4558 | Bar

[<RequireQualifiedAccess>]
module Foo4559 =
    let foo: Foo4559 = Foo4559.Foo Foo4558.foo
