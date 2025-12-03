namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6883 = Foo of Foo6882 | Bar

[<RequireQualifiedAccess>]
module Foo6883 =
    let foo: Foo6883 = Foo6883.Foo Foo6882.foo
