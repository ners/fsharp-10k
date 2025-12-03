namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6925 = Foo of Foo6924 | Bar

[<RequireQualifiedAccess>]
module Foo6925 =
    let foo: Foo6925 = Foo6925.Foo Foo6924.foo
