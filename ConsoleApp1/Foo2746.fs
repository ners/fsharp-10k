namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2746 = Foo of Foo2745 | Bar

[<RequireQualifiedAccess>]
module Foo2746 =
    let foo: Foo2746 = Foo2746.Foo Foo2745.foo
