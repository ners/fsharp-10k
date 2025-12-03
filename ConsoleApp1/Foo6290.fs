namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6290 = Foo of Foo6289 | Bar

[<RequireQualifiedAccess>]
module Foo6290 =
    let foo: Foo6290 = Foo6290.Foo Foo6289.foo
