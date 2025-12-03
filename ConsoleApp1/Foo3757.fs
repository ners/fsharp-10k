namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3757 = Foo of Foo3756 | Bar

[<RequireQualifiedAccess>]
module Foo3757 =
    let foo: Foo3757 = Foo3757.Foo Foo3756.foo
