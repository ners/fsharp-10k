namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3226 = Foo of Foo3225 | Bar

[<RequireQualifiedAccess>]
module Foo3226 =
    let foo: Foo3226 = Foo3226.Foo Foo3225.foo
