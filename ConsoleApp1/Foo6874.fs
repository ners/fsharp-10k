namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6874 = Foo of Foo6873 | Bar

[<RequireQualifiedAccess>]
module Foo6874 =
    let foo: Foo6874 = Foo6874.Foo Foo6873.foo
