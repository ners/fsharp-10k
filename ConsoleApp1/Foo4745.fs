namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4745 = Foo of Foo4744 | Bar

[<RequireQualifiedAccess>]
module Foo4745 =
    let foo: Foo4745 = Foo4745.Foo Foo4744.foo
