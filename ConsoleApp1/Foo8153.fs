namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8153 = Foo of Foo8152 | Bar

[<RequireQualifiedAccess>]
module Foo8153 =
    let foo: Foo8153 = Foo8153.Foo Foo8152.foo
