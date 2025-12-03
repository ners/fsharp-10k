namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6365 = Foo of Foo6364 | Bar

[<RequireQualifiedAccess>]
module Foo6365 =
    let foo: Foo6365 = Foo6365.Foo Foo6364.foo
