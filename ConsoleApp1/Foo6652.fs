namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6652 = Foo of Foo6651 | Bar

[<RequireQualifiedAccess>]
module Foo6652 =
    let foo: Foo6652 = Foo6652.Foo Foo6651.foo
