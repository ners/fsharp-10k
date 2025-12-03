namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8980 = Foo of Foo8979 | Bar

[<RequireQualifiedAccess>]
module Foo8980 =
    let foo: Foo8980 = Foo8980.Foo Foo8979.foo
