namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo115 = Foo of Foo114 | Bar

[<RequireQualifiedAccess>]
module Foo115 =
    let foo: Foo115 = Foo115.Foo Foo114.foo
