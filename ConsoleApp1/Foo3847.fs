namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3847 = Foo of Foo3846 | Bar

[<RequireQualifiedAccess>]
module Foo3847 =
    let foo: Foo3847 = Foo3847.Foo Foo3846.foo
