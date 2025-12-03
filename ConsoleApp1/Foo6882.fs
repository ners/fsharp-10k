namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6882 = Foo of Foo6881 | Bar

[<RequireQualifiedAccess>]
module Foo6882 =
    let foo: Foo6882 = Foo6882.Foo Foo6881.foo
