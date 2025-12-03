namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6849 = Foo of Foo6848 | Bar

[<RequireQualifiedAccess>]
module Foo6849 =
    let foo: Foo6849 = Foo6849.Foo Foo6848.foo
