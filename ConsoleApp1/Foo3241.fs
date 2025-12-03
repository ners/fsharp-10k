namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3241 = Foo of Foo3240 | Bar

[<RequireQualifiedAccess>]
module Foo3241 =
    let foo: Foo3241 = Foo3241.Foo Foo3240.foo
