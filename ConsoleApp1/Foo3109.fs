namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3109 = Foo of Foo3108 | Bar

[<RequireQualifiedAccess>]
module Foo3109 =
    let foo: Foo3109 = Foo3109.Foo Foo3108.foo
