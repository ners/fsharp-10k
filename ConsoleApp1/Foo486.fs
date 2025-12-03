namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo486 = Foo of Foo485 | Bar

[<RequireQualifiedAccess>]
module Foo486 =
    let foo: Foo486 = Foo486.Foo Foo485.foo
