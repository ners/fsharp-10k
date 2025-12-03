namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4391 = Foo of Foo4390 | Bar

[<RequireQualifiedAccess>]
module Foo4391 =
    let foo: Foo4391 = Foo4391.Foo Foo4390.foo
