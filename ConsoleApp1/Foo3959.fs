namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3959 = Foo of Foo3958 | Bar

[<RequireQualifiedAccess>]
module Foo3959 =
    let foo: Foo3959 = Foo3959.Foo Foo3958.foo
