namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo294 = Foo of Foo293 | Bar

[<RequireQualifiedAccess>]
module Foo294 =
    let foo: Foo294 = Foo294.Foo Foo293.foo
