namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8418 = Foo of Foo8417 | Bar

[<RequireQualifiedAccess>]
module Foo8418 =
    let foo: Foo8418 = Foo8418.Foo Foo8417.foo
