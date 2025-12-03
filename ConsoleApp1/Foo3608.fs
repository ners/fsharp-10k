namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3608 = Foo of Foo3607 | Bar

[<RequireQualifiedAccess>]
module Foo3608 =
    let foo: Foo3608 = Foo3608.Foo Foo3607.foo
