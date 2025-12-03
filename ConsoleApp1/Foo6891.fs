namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6891 = Foo of Foo6890 | Bar

[<RequireQualifiedAccess>]
module Foo6891 =
    let foo: Foo6891 = Foo6891.Foo Foo6890.foo
