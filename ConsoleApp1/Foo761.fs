namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo761 = Foo of Foo760 | Bar

[<RequireQualifiedAccess>]
module Foo761 =
    let foo: Foo761 = Foo761.Foo Foo760.foo
