namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8817 = Foo of Foo8816 | Bar

[<RequireQualifiedAccess>]
module Foo8817 =
    let foo: Foo8817 = Foo8817.Foo Foo8816.foo
