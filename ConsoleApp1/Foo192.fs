namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo192 = Foo of Foo191 | Bar

[<RequireQualifiedAccess>]
module Foo192 =
    let foo: Foo192 = Foo192.Foo Foo191.foo
