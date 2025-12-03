namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3918 = Foo of Foo3917 | Bar

[<RequireQualifiedAccess>]
module Foo3918 =
    let foo: Foo3918 = Foo3918.Foo Foo3917.foo
