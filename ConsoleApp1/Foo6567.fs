namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6567 = Foo of Foo6566 | Bar

[<RequireQualifiedAccess>]
module Foo6567 =
    let foo: Foo6567 = Foo6567.Foo Foo6566.foo
