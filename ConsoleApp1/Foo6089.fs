namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6089 = Foo of Foo6088 | Bar

[<RequireQualifiedAccess>]
module Foo6089 =
    let foo: Foo6089 = Foo6089.Foo Foo6088.foo
