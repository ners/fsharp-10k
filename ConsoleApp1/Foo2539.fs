namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2539 = Foo of Foo2538 | Bar

[<RequireQualifiedAccess>]
module Foo2539 =
    let foo: Foo2539 = Foo2539.Foo Foo2538.foo
