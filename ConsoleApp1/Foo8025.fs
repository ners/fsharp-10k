namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8025 = Foo of Foo8024 | Bar

[<RequireQualifiedAccess>]
module Foo8025 =
    let foo: Foo8025 = Foo8025.Foo Foo8024.foo
