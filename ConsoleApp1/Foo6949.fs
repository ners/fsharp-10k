namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6949 = Foo of Foo6948 | Bar

[<RequireQualifiedAccess>]
module Foo6949 =
    let foo: Foo6949 = Foo6949.Foo Foo6948.foo
