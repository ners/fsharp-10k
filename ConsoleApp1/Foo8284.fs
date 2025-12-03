namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8284 = Foo of Foo8283 | Bar

[<RequireQualifiedAccess>]
module Foo8284 =
    let foo: Foo8284 = Foo8284.Foo Foo8283.foo
