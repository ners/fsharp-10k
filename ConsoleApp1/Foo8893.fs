namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8893 = Foo of Foo8892 | Bar

[<RequireQualifiedAccess>]
module Foo8893 =
    let foo: Foo8893 = Foo8893.Foo Foo8892.foo
