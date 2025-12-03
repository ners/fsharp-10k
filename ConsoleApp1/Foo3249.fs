namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3249 = Foo of Foo3248 | Bar

[<RequireQualifiedAccess>]
module Foo3249 =
    let foo: Foo3249 = Foo3249.Foo Foo3248.foo
