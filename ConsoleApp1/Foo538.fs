namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo538 = Foo of Foo537 | Bar

[<RequireQualifiedAccess>]
module Foo538 =
    let foo: Foo538 = Foo538.Foo Foo537.foo
