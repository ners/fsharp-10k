namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6284 = Foo of Foo6283 | Bar

[<RequireQualifiedAccess>]
module Foo6284 =
    let foo: Foo6284 = Foo6284.Foo Foo6283.foo
