namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo946 = Foo of Foo945 | Bar

[<RequireQualifiedAccess>]
module Foo946 =
    let foo: Foo946 = Foo946.Foo Foo945.foo
