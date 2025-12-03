namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3200 = Foo of Foo3199 | Bar

[<RequireQualifiedAccess>]
module Foo3200 =
    let foo: Foo3200 = Foo3200.Foo Foo3199.foo
