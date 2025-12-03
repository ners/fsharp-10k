namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3905 = Foo of Foo3904 | Bar

[<RequireQualifiedAccess>]
module Foo3905 =
    let foo: Foo3905 = Foo3905.Foo Foo3904.foo
