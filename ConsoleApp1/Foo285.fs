namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo285 = Foo of Foo284 | Bar

[<RequireQualifiedAccess>]
module Foo285 =
    let foo: Foo285 = Foo285.Foo Foo284.foo
