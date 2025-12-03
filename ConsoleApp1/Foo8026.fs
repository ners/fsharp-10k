namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8026 = Foo of Foo8025 | Bar

[<RequireQualifiedAccess>]
module Foo8026 =
    let foo: Foo8026 = Foo8026.Foo Foo8025.foo
