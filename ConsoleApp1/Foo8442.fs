namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8442 = Foo of Foo8441 | Bar

[<RequireQualifiedAccess>]
module Foo8442 =
    let foo: Foo8442 = Foo8442.Foo Foo8441.foo
