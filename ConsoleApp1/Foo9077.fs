namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9077 = Foo of Foo9076 | Bar

[<RequireQualifiedAccess>]
module Foo9077 =
    let foo: Foo9077 = Foo9077.Foo Foo9076.foo
