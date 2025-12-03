namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3873 = Foo of Foo3872 | Bar

[<RequireQualifiedAccess>]
module Foo3873 =
    let foo: Foo3873 = Foo3873.Foo Foo3872.foo
