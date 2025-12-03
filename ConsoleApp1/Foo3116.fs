namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3116 = Foo of Foo3115 | Bar

[<RequireQualifiedAccess>]
module Foo3116 =
    let foo: Foo3116 = Foo3116.Foo Foo3115.foo
