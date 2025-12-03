namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3308 = Foo of Foo3307 | Bar

[<RequireQualifiedAccess>]
module Foo3308 =
    let foo: Foo3308 = Foo3308.Foo Foo3307.foo
