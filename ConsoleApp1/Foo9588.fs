namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9588 = Foo of Foo9587 | Bar

[<RequireQualifiedAccess>]
module Foo9588 =
    let foo: Foo9588 = Foo9588.Foo Foo9587.foo
