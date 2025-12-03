namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo626 = Foo of Foo625 | Bar

[<RequireQualifiedAccess>]
module Foo626 =
    let foo: Foo626 = Foo626.Foo Foo625.foo
