namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo282 = Foo of Foo281 | Bar

[<RequireQualifiedAccess>]
module Foo282 =
    let foo: Foo282 = Foo282.Foo Foo281.foo
