namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3893 = Foo of Foo3892 | Bar

[<RequireQualifiedAccess>]
module Foo3893 =
    let foo: Foo3893 = Foo3893.Foo Foo3892.foo
