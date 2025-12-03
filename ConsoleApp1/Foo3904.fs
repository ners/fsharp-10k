namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3904 = Foo of Foo3903 | Bar

[<RequireQualifiedAccess>]
module Foo3904 =
    let foo: Foo3904 = Foo3904.Foo Foo3903.foo
