namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6324 = Foo of Foo6323 | Bar

[<RequireQualifiedAccess>]
module Foo6324 =
    let foo: Foo6324 = Foo6324.Foo Foo6323.foo
