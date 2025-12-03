namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo897 = Foo of Foo896 | Bar

[<RequireQualifiedAccess>]
module Foo897 =
    let foo: Foo897 = Foo897.Foo Foo896.foo
