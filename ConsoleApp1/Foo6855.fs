namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6855 = Foo of Foo6854 | Bar

[<RequireQualifiedAccess>]
module Foo6855 =
    let foo: Foo6855 = Foo6855.Foo Foo6854.foo
