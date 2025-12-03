namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo593 = Foo of Foo592 | Bar

[<RequireQualifiedAccess>]
module Foo593 =
    let foo: Foo593 = Foo593.Foo Foo592.foo
