namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6083 = Foo of Foo6082 | Bar

[<RequireQualifiedAccess>]
module Foo6083 =
    let foo: Foo6083 = Foo6083.Foo Foo6082.foo
