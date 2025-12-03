namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8285 = Foo of Foo8284 | Bar

[<RequireQualifiedAccess>]
module Foo8285 =
    let foo: Foo8285 = Foo8285.Foo Foo8284.foo
