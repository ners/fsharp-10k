namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8389 = Foo of Foo8388 | Bar

[<RequireQualifiedAccess>]
module Foo8389 =
    let foo: Foo8389 = Foo8389.Foo Foo8388.foo
