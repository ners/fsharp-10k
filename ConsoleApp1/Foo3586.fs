namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3586 = Foo of Foo3585 | Bar

[<RequireQualifiedAccess>]
module Foo3586 =
    let foo: Foo3586 = Foo3586.Foo Foo3585.foo
