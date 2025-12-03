namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3058 = Foo of Foo3057 | Bar

[<RequireQualifiedAccess>]
module Foo3058 =
    let foo: Foo3058 = Foo3058.Foo Foo3057.foo
