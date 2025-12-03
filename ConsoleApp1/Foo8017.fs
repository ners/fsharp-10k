namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8017 = Foo of Foo8016 | Bar

[<RequireQualifiedAccess>]
module Foo8017 =
    let foo: Foo8017 = Foo8017.Foo Foo8016.foo
