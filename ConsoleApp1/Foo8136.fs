namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8136 = Foo of Foo8135 | Bar

[<RequireQualifiedAccess>]
module Foo8136 =
    let foo: Foo8136 = Foo8136.Foo Foo8135.foo
