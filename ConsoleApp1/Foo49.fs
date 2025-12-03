namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo49 = Foo of Foo48 | Bar

[<RequireQualifiedAccess>]
module Foo49 =
    let foo: Foo49 = Foo49.Foo Foo48.foo
