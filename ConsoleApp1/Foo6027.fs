namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6027 = Foo of Foo6026 | Bar

[<RequireQualifiedAccess>]
module Foo6027 =
    let foo: Foo6027 = Foo6027.Foo Foo6026.foo
