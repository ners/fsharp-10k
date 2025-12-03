namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8726 = Foo of Foo8725 | Bar

[<RequireQualifiedAccess>]
module Foo8726 =
    let foo: Foo8726 = Foo8726.Foo Foo8725.foo
