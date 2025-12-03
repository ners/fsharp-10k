namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4018 = Foo of Foo4017 | Bar

[<RequireQualifiedAccess>]
module Foo4018 =
    let foo: Foo4018 = Foo4018.Foo Foo4017.foo
