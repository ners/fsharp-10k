namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo786 = Foo of Foo785 | Bar

[<RequireQualifiedAccess>]
module Foo786 =
    let foo: Foo786 = Foo786.Foo Foo785.foo
