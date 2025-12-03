namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9910 = Foo of Foo9909 | Bar

[<RequireQualifiedAccess>]
module Foo9910 =
    let foo: Foo9910 = Foo9910.Foo Foo9909.foo
