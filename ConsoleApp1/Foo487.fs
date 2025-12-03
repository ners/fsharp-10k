namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo487 = Foo of Foo486 | Bar

[<RequireQualifiedAccess>]
module Foo487 =
    let foo: Foo487 = Foo487.Foo Foo486.foo
