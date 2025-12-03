namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8318 = Foo of Foo8317 | Bar

[<RequireQualifiedAccess>]
module Foo8318 =
    let foo: Foo8318 = Foo8318.Foo Foo8317.foo
