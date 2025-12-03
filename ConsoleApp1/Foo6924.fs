namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6924 = Foo of Foo6923 | Bar

[<RequireQualifiedAccess>]
module Foo6924 =
    let foo: Foo6924 = Foo6924.Foo Foo6923.foo
