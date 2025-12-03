namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo369 = Foo of Foo368 | Bar

[<RequireQualifiedAccess>]
module Foo369 =
    let foo: Foo369 = Foo369.Foo Foo368.foo
