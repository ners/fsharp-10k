namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8808 = Foo of Foo8807 | Bar

[<RequireQualifiedAccess>]
module Foo8808 =
    let foo: Foo8808 = Foo8808.Foo Foo8807.foo
