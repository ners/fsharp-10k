namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6271 = Foo of Foo6270 | Bar

[<RequireQualifiedAccess>]
module Foo6271 =
    let foo: Foo6271 = Foo6271.Foo Foo6270.foo
