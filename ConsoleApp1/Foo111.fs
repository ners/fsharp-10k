namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo111 = Foo of Foo110 | Bar

[<RequireQualifiedAccess>]
module Foo111 =
    let foo: Foo111 = Foo111.Foo Foo110.foo
