namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3194 = Foo of Foo3193 | Bar

[<RequireQualifiedAccess>]
module Foo3194 =
    let foo: Foo3194 = Foo3194.Foo Foo3193.foo
