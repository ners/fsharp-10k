namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8892 = Foo of Foo8891 | Bar

[<RequireQualifiedAccess>]
module Foo8892 =
    let foo: Foo8892 = Foo8892.Foo Foo8891.foo
