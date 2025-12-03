namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3872 = Foo of Foo3871 | Bar

[<RequireQualifiedAccess>]
module Foo3872 =
    let foo: Foo3872 = Foo3872.Foo Foo3871.foo
