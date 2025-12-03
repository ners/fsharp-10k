namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6074 = Foo of Foo6073 | Bar

[<RequireQualifiedAccess>]
module Foo6074 =
    let foo: Foo6074 = Foo6074.Foo Foo6073.foo
