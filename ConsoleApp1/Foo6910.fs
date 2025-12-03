namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6910 = Foo of Foo6909 | Bar

[<RequireQualifiedAccess>]
module Foo6910 =
    let foo: Foo6910 = Foo6910.Foo Foo6909.foo
