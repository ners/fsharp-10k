namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6844 = Foo of Foo6843 | Bar

[<RequireQualifiedAccess>]
module Foo6844 =
    let foo: Foo6844 = Foo6844.Foo Foo6843.foo
