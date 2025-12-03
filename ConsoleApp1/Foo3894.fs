namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3894 = Foo of Foo3893 | Bar

[<RequireQualifiedAccess>]
module Foo3894 =
    let foo: Foo3894 = Foo3894.Foo Foo3893.foo
