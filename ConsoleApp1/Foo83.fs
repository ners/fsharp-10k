namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo83 = Foo of Foo82 | Bar

[<RequireQualifiedAccess>]
module Foo83 =
    let foo: Foo83 = Foo83.Foo Foo82.foo
