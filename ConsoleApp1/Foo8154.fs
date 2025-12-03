namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8154 = Foo of Foo8153 | Bar

[<RequireQualifiedAccess>]
module Foo8154 =
    let foo: Foo8154 = Foo8154.Foo Foo8153.foo
