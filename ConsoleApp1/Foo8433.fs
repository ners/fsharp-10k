namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8433 = Foo of Foo8432 | Bar

[<RequireQualifiedAccess>]
module Foo8433 =
    let foo: Foo8433 = Foo8433.Foo Foo8432.foo
