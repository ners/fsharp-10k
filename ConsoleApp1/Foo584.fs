namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo584 = Foo of Foo583 | Bar

[<RequireQualifiedAccess>]
module Foo584 =
    let foo: Foo584 = Foo584.Foo Foo583.foo
