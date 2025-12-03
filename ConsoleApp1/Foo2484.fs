namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2484 = Foo of Foo2483 | Bar

[<RequireQualifiedAccess>]
module Foo2484 =
    let foo: Foo2484 = Foo2484.Foo Foo2483.foo
