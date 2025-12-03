namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo537 = Foo of Foo536 | Bar

[<RequireQualifiedAccess>]
module Foo537 =
    let foo: Foo537 = Foo537.Foo Foo536.foo
