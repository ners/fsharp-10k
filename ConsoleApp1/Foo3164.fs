namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3164 = Foo of Foo3163 | Bar

[<RequireQualifiedAccess>]
module Foo3164 =
    let foo: Foo3164 = Foo3164.Foo Foo3163.foo
