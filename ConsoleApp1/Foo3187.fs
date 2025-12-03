namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3187 = Foo of Foo3186 | Bar

[<RequireQualifiedAccess>]
module Foo3187 =
    let foo: Foo3187 = Foo3187.Foo Foo3186.foo
