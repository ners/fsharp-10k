namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8295 = Foo of Foo8294 | Bar

[<RequireQualifiedAccess>]
module Foo8295 =
    let foo: Foo8295 = Foo8295.Foo Foo8294.foo
