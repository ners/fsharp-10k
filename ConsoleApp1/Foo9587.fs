namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9587 = Foo of Foo9586 | Bar

[<RequireQualifiedAccess>]
module Foo9587 =
    let foo: Foo9587 = Foo9587.Foo Foo9586.foo
