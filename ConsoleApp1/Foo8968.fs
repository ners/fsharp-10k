namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8968 = Foo of Foo8967 | Bar

[<RequireQualifiedAccess>]
module Foo8968 =
    let foo: Foo8968 = Foo8968.Foo Foo8967.foo
