namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3888 = Foo of Foo3887 | Bar

[<RequireQualifiedAccess>]
module Foo3888 =
    let foo: Foo3888 = Foo3888.Foo Foo3887.foo
