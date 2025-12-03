namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo472 = Foo of Foo471 | Bar

[<RequireQualifiedAccess>]
module Foo472 =
    let foo: Foo472 = Foo472.Foo Foo471.foo
