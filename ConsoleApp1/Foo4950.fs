namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4950 = Foo of Foo4949 | Bar

[<RequireQualifiedAccess>]
module Foo4950 =
    let foo: Foo4950 = Foo4950.Foo Foo4949.foo
