namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8257 = Foo of Foo8256 | Bar

[<RequireQualifiedAccess>]
module Foo8257 =
    let foo: Foo8257 = Foo8257.Foo Foo8256.foo
