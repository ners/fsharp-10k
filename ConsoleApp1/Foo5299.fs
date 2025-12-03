namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5299 = Foo of Foo5298 | Bar

[<RequireQualifiedAccess>]
module Foo5299 =
    let foo: Foo5299 = Foo5299.Foo Foo5298.foo
