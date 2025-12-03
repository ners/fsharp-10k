namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo495 = Foo of Foo494 | Bar

[<RequireQualifiedAccess>]
module Foo495 =
    let foo: Foo495 = Foo495.Foo Foo494.foo
