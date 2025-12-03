namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3018 = Foo of Foo3017 | Bar

[<RequireQualifiedAccess>]
module Foo3018 =
    let foo: Foo3018 = Foo3018.Foo Foo3017.foo
