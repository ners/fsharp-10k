namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3525 = Foo of Foo3524 | Bar

[<RequireQualifiedAccess>]
module Foo3525 =
    let foo: Foo3525 = Foo3525.Foo Foo3524.foo
