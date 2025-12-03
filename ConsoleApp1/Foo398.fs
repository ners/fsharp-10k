namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo398 = Foo of Foo397 | Bar

[<RequireQualifiedAccess>]
module Foo398 =
    let foo: Foo398 = Foo398.Foo Foo397.foo
