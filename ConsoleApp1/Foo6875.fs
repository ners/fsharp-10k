namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6875 = Foo of Foo6874 | Bar

[<RequireQualifiedAccess>]
module Foo6875 =
    let foo: Foo6875 = Foo6875.Foo Foo6874.foo
