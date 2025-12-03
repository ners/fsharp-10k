namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo278 = Foo of Foo277 | Bar

[<RequireQualifiedAccess>]
module Foo278 =
    let foo: Foo278 = Foo278.Foo Foo277.foo
