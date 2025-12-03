namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6554 = Foo of Foo6553 | Bar

[<RequireQualifiedAccess>]
module Foo6554 =
    let foo: Foo6554 = Foo6554.Foo Foo6553.foo
