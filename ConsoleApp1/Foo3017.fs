namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3017 = Foo of Foo3016 | Bar

[<RequireQualifiedAccess>]
module Foo3017 =
    let foo: Foo3017 = Foo3017.Foo Foo3016.foo
