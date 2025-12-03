namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2592 = Foo of Foo2591 | Bar

[<RequireQualifiedAccess>]
module Foo2592 =
    let foo: Foo2592 = Foo2592.Foo Foo2591.foo
