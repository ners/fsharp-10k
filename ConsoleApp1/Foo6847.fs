namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6847 = Foo of Foo6846 | Bar

[<RequireQualifiedAccess>]
module Foo6847 =
    let foo: Foo6847 = Foo6847.Foo Foo6846.foo
