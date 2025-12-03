namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6480 = Foo of Foo6479 | Bar

[<RequireQualifiedAccess>]
module Foo6480 =
    let foo: Foo6480 = Foo6480.Foo Foo6479.foo
