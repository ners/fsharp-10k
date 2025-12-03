namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo133 = Foo of Foo132 | Bar

[<RequireQualifiedAccess>]
module Foo133 =
    let foo: Foo133 = Foo133.Foo Foo132.foo
