namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo925 = Foo of Foo924 | Bar

[<RequireQualifiedAccess>]
module Foo925 =
    let foo: Foo925 = Foo925.Foo Foo924.foo
