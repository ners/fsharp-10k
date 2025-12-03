namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo670 = Foo of Foo669 | Bar

[<RequireQualifiedAccess>]
module Foo670 =
    let foo: Foo670 = Foo670.Foo Foo669.foo
