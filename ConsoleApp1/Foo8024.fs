namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8024 = Foo of Foo8023 | Bar

[<RequireQualifiedAccess>]
module Foo8024 =
    let foo: Foo8024 = Foo8024.Foo Foo8023.foo
