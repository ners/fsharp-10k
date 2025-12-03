namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4677 = Foo of Foo4676 | Bar

[<RequireQualifiedAccess>]
module Foo4677 =
    let foo: Foo4677 = Foo4677.Foo Foo4676.foo
