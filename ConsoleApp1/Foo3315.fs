namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3315 = Foo of Foo3314 | Bar

[<RequireQualifiedAccess>]
module Foo3315 =
    let foo: Foo3315 = Foo3315.Foo Foo3314.foo
