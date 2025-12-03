namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3896 = Foo of Foo3895 | Bar

[<RequireQualifiedAccess>]
module Foo3896 =
    let foo: Foo3896 = Foo3896.Foo Foo3895.foo
