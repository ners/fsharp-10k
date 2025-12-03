namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2558 = Foo of Foo2557 | Bar

[<RequireQualifiedAccess>]
module Foo2558 =
    let foo: Foo2558 = Foo2558.Foo Foo2557.foo
