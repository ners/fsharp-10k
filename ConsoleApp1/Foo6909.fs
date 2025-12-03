namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6909 = Foo of Foo6908 | Bar

[<RequireQualifiedAccess>]
module Foo6909 =
    let foo: Foo6909 = Foo6909.Foo Foo6908.foo
