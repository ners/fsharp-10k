namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8018 = Foo of Foo8017 | Bar

[<RequireQualifiedAccess>]
module Foo8018 =
    let foo: Foo8018 = Foo8018.Foo Foo8017.foo
