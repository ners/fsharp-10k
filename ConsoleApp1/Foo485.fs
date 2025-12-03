namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo485 = Foo of Foo484 | Bar

[<RequireQualifiedAccess>]
module Foo485 =
    let foo: Foo485 = Foo485.Foo Foo484.foo
