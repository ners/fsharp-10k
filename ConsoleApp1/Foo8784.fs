namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8784 = Foo of Foo8783 | Bar

[<RequireQualifiedAccess>]
module Foo8784 =
    let foo: Foo8784 = Foo8784.Foo Foo8783.foo
