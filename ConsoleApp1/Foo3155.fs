namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3155 = Foo of Foo3154 | Bar

[<RequireQualifiedAccess>]
module Foo3155 =
    let foo: Foo3155 = Foo3155.Foo Foo3154.foo
