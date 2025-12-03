namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8846 = Foo of Foo8845 | Bar

[<RequireQualifiedAccess>]
module Foo8846 =
    let foo: Foo8846 = Foo8846.Foo Foo8845.foo
