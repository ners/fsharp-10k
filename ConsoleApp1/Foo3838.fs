namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3838 = Foo of Foo3837 | Bar

[<RequireQualifiedAccess>]
module Foo3838 =
    let foo: Foo3838 = Foo3838.Foo Foo3837.foo
