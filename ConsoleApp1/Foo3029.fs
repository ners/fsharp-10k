namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3029 = Foo of Foo3028 | Bar

[<RequireQualifiedAccess>]
module Foo3029 =
    let foo: Foo3029 = Foo3029.Foo Foo3028.foo
