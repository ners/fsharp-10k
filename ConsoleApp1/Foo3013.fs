namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3013 = Foo of Foo3012 | Bar

[<RequireQualifiedAccess>]
module Foo3013 =
    let foo: Foo3013 = Foo3013.Foo Foo3012.foo
