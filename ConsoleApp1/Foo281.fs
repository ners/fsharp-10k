namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo281 = Foo of Foo280 | Bar

[<RequireQualifiedAccess>]
module Foo281 =
    let foo: Foo281 = Foo281.Foo Foo280.foo
