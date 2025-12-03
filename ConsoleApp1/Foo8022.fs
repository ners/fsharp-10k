namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8022 = Foo of Foo8021 | Bar

[<RequireQualifiedAccess>]
module Foo8022 =
    let foo: Foo8022 = Foo8022.Foo Foo8021.foo
