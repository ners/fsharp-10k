namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8294 = Foo of Foo8293 | Bar

[<RequireQualifiedAccess>]
module Foo8294 =
    let foo: Foo8294 = Foo8294.Foo Foo8293.foo
