namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6396 = Foo of Foo6395 | Bar

[<RequireQualifiedAccess>]
module Foo6396 =
    let foo: Foo6396 = Foo6396.Foo Foo6395.foo
