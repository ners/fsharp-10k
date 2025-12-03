namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6568 = Foo of Foo6567 | Bar

[<RequireQualifiedAccess>]
module Foo6568 =
    let foo: Foo6568 = Foo6568.Foo Foo6567.foo
