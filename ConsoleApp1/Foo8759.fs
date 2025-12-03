namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8759 = Foo of Foo8758 | Bar

[<RequireQualifiedAccess>]
module Foo8759 =
    let foo: Foo8759 = Foo8759.Foo Foo8758.foo
