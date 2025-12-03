namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3906 = Foo of Foo3905 | Bar

[<RequireQualifiedAccess>]
module Foo3906 =
    let foo: Foo3906 = Foo3906.Foo Foo3905.foo
