namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8278 = Foo of Foo8277 | Bar

[<RequireQualifiedAccess>]
module Foo8278 =
    let foo: Foo8278 = Foo8278.Foo Foo8277.foo
