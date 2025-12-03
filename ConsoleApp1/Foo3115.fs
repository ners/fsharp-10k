namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3115 = Foo of Foo3114 | Bar

[<RequireQualifiedAccess>]
module Foo3115 =
    let foo: Foo3115 = Foo3115.Foo Foo3114.foo
