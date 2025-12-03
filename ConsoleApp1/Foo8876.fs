namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8876 = Foo of Foo8875 | Bar

[<RequireQualifiedAccess>]
module Foo8876 =
    let foo: Foo8876 = Foo8876.Foo Foo8875.foo
