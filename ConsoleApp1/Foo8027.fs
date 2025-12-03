namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8027 = Foo of Foo8026 | Bar

[<RequireQualifiedAccess>]
module Foo8027 =
    let foo: Foo8027 = Foo8027.Foo Foo8026.foo
