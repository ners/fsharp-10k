namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6282 = Foo of Foo6281 | Bar

[<RequireQualifiedAccess>]
module Foo6282 =
    let foo: Foo6282 = Foo6282.Foo Foo6281.foo
