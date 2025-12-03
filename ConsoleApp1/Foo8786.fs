namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8786 = Foo of Foo8785 | Bar

[<RequireQualifiedAccess>]
module Foo8786 =
    let foo: Foo8786 = Foo8786.Foo Foo8785.foo
