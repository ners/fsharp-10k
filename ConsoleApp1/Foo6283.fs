namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6283 = Foo of Foo6282 | Bar

[<RequireQualifiedAccess>]
module Foo6283 =
    let foo: Foo6283 = Foo6283.Foo Foo6282.foo
