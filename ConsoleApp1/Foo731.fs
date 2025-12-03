namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo731 = Foo of Foo730 | Bar

[<RequireQualifiedAccess>]
module Foo731 =
    let foo: Foo731 = Foo731.Foo Foo730.foo
