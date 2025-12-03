namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2786 = Foo of Foo2785 | Bar

[<RequireQualifiedAccess>]
module Foo2786 =
    let foo: Foo2786 = Foo2786.Foo Foo2785.foo
