namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3030 = Foo of Foo3029 | Bar

[<RequireQualifiedAccess>]
module Foo3030 =
    let foo: Foo3030 = Foo3030.Foo Foo3029.foo
