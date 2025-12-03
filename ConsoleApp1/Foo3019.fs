namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3019 = Foo of Foo3018 | Bar

[<RequireQualifiedAccess>]
module Foo3019 =
    let foo: Foo3019 = Foo3019.Foo Foo3018.foo
