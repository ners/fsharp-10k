namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3079 = Foo of Foo3078 | Bar

[<RequireQualifiedAccess>]
module Foo3079 =
    let foo: Foo3079 = Foo3079.Foo Foo3078.foo
