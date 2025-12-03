namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo902 = Foo of Foo901 | Bar

[<RequireQualifiedAccess>]
module Foo902 =
    let foo: Foo902 = Foo902.Foo Foo901.foo
