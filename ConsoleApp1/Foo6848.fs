namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6848 = Foo of Foo6847 | Bar

[<RequireQualifiedAccess>]
module Foo6848 =
    let foo: Foo6848 = Foo6848.Foo Foo6847.foo
