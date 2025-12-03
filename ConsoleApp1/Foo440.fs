namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo440 = Foo of Foo439 | Bar

[<RequireQualifiedAccess>]
module Foo440 =
    let foo: Foo440 = Foo440.Foo Foo439.foo
