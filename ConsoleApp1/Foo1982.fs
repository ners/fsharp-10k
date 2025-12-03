namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1982 = Foo of Foo1981 | Bar

[<RequireQualifiedAccess>]
module Foo1982 =
    let foo: Foo1982 = Foo1982.Foo Foo1981.foo
