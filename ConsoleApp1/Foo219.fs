namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo219 = Foo of Foo218 | Bar

[<RequireQualifiedAccess>]
module Foo219 =
    let foo: Foo219 = Foo219.Foo Foo218.foo
