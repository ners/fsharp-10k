namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6197 = Foo of Foo6196 | Bar

[<RequireQualifiedAccess>]
module Foo6197 =
    let foo: Foo6197 = Foo6197.Foo Foo6196.foo
