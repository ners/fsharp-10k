namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6845 = Foo of Foo6844 | Bar

[<RequireQualifiedAccess>]
module Foo6845 =
    let foo: Foo6845 = Foo6845.Foo Foo6844.foo
