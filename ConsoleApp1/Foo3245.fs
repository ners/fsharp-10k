namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3245 = Foo of Foo3244 | Bar

[<RequireQualifiedAccess>]
module Foo3245 =
    let foo: Foo3245 = Foo3245.Foo Foo3244.foo
