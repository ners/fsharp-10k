namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8785 = Foo of Foo8784 | Bar

[<RequireQualifiedAccess>]
module Foo8785 =
    let foo: Foo8785 = Foo8785.Foo Foo8784.foo
