namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo861 = Foo of Foo860 | Bar

[<RequireQualifiedAccess>]
module Foo861 =
    let foo: Foo861 = Foo861.Foo Foo860.foo
