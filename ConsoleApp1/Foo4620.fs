namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4620 = Foo of Foo4619 | Bar

[<RequireQualifiedAccess>]
module Foo4620 =
    let foo: Foo4620 = Foo4620.Foo Foo4619.foo
