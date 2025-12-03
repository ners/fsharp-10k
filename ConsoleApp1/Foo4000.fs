namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4000 = Foo of Foo3999 | Bar

[<RequireQualifiedAccess>]
module Foo4000 =
    let foo: Foo4000 = Foo4000.Foo Foo3999.foo
