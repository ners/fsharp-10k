namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo370 = Foo of Foo369 | Bar

[<RequireQualifiedAccess>]
module Foo370 =
    let foo: Foo370 = Foo370.Foo Foo369.foo
