namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo536 = Foo of Foo535 | Bar

[<RequireQualifiedAccess>]
module Foo536 =
    let foo: Foo536 = Foo536.Foo Foo535.foo
