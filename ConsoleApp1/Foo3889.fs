namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3889 = Foo of Foo3888 | Bar

[<RequireQualifiedAccess>]
module Foo3889 =
    let foo: Foo3889 = Foo3889.Foo Foo3888.foo
