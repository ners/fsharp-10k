namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3027 = Foo of Foo3026 | Bar

[<RequireQualifiedAccess>]
module Foo3027 =
    let foo: Foo3027 = Foo3027.Foo Foo3026.foo
