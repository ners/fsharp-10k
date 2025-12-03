namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3217 = Foo of Foo3216 | Bar

[<RequireQualifiedAccess>]
module Foo3217 =
    let foo: Foo3217 = Foo3217.Foo Foo3216.foo
