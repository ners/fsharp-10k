namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo286 = Foo of Foo285 | Bar

[<RequireQualifiedAccess>]
module Foo286 =
    let foo: Foo286 = Foo286.Foo Foo285.foo
