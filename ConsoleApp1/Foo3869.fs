namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3869 = Foo of Foo3868 | Bar

[<RequireQualifiedAccess>]
module Foo3869 =
    let foo: Foo3869 = Foo3869.Foo Foo3868.foo
