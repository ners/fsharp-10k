namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo181 = Foo of Foo180 | Bar

[<RequireQualifiedAccess>]
module Foo181 =
    let foo: Foo181 = Foo181.Foo Foo180.foo
