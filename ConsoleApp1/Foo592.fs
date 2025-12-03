namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo592 = Foo of Foo591 | Bar

[<RequireQualifiedAccess>]
module Foo592 =
    let foo: Foo592 = Foo592.Foo Foo591.foo
