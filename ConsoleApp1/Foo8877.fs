namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8877 = Foo of Foo8876 | Bar

[<RequireQualifiedAccess>]
module Foo8877 =
    let foo: Foo8877 = Foo8877.Foo Foo8876.foo
