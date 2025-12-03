namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3020 = Foo of Foo3019 | Bar

[<RequireQualifiedAccess>]
module Foo3020 =
    let foo: Foo3020 = Foo3020.Foo Foo3019.foo
