namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8982 = Foo of Foo8981 | Bar

[<RequireQualifiedAccess>]
module Foo8982 =
    let foo: Foo8982 = Foo8982.Foo Foo8981.foo
