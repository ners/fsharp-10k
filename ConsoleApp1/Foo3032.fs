namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3032 = Foo of Foo3031 | Bar

[<RequireQualifiedAccess>]
module Foo3032 =
    let foo: Foo3032 = Foo3032.Foo Foo3031.foo
