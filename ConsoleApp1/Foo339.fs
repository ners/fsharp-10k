namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo339 = Foo of Foo338 | Bar

[<RequireQualifiedAccess>]
module Foo339 =
    let foo: Foo339 = Foo339.Foo Foo338.foo
