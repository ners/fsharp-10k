namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3870 = Foo of Foo3869 | Bar

[<RequireQualifiedAccess>]
module Foo3870 =
    let foo: Foo3870 = Foo3870.Foo Foo3869.foo
