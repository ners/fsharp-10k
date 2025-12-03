namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3186 = Foo of Foo3185 | Bar

[<RequireQualifiedAccess>]
module Foo3186 =
    let foo: Foo3186 = Foo3186.Foo Foo3185.foo
