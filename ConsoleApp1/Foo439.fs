namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo439 = Foo of Foo438 | Bar

[<RequireQualifiedAccess>]
module Foo439 =
    let foo: Foo439 = Foo439.Foo Foo438.foo
