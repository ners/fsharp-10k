namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3154 = Foo of Foo3153 | Bar

[<RequireQualifiedAccess>]
module Foo3154 =
    let foo: Foo3154 = Foo3154.Foo Foo3153.foo
