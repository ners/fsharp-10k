namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo594 = Foo of Foo593 | Bar

[<RequireQualifiedAccess>]
module Foo594 =
    let foo: Foo594 = Foo594.Foo Foo593.foo
