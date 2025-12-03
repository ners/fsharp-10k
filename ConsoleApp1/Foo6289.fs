namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6289 = Foo of Foo6288 | Bar

[<RequireQualifiedAccess>]
module Foo6289 =
    let foo: Foo6289 = Foo6289.Foo Foo6288.foo
