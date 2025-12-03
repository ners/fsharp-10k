namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6621 = Foo of Foo6620 | Bar

[<RequireQualifiedAccess>]
module Foo6621 =
    let foo: Foo6621 = Foo6621.Foo Foo6620.foo
