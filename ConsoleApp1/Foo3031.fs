namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3031 = Foo of Foo3030 | Bar

[<RequireQualifiedAccess>]
module Foo3031 =
    let foo: Foo3031 = Foo3031.Foo Foo3030.foo
