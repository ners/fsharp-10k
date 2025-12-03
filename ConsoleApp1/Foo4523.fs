namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4523 = Foo of Foo4522 | Bar

[<RequireQualifiedAccess>]
module Foo4523 =
    let foo: Foo4523 = Foo4523.Foo Foo4522.foo
