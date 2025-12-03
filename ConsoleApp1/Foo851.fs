namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo851 = Foo of Foo850 | Bar

[<RequireQualifiedAccess>]
module Foo851 =
    let foo: Foo851 = Foo851.Foo Foo850.foo
