namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8112 = Foo of Foo8111 | Bar

[<RequireQualifiedAccess>]
module Foo8112 =
    let foo: Foo8112 = Foo8112.Foo Foo8111.foo
